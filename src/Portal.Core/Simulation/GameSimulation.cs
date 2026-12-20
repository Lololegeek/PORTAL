using Portal.Core.Maps;
using Portal.Core.Servers;
using Portal.GMod.Entities.Model;
using Portal.GMod.Files.Mounts;
using Portal.GMod.Gamemodes;
using Portal.GMod.Networking;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Simulation;

/// <summary>Runs a request: a script or a server, the players who join it and, on demand, their clients.</summary>
internal sealed class GameSimulation : IDisposable
{
    /// <summary>The number of times the server and its clients can answer each other without time passing.</summary>
    private const int MaxExchanges = 100;

    private readonly ILuaRuntimeFactory _runtimeFactory;
    private readonly ScriptRequest _request;
    private readonly SimulationLog _log;
    private readonly IFileMount _luaFiles;
    private readonly SimulatedNetwork _network = new();
    private readonly NetworkStringTable _strings = new();
    private readonly SimulatedMachine _host;
    private readonly List<SimulatedClient> _clients = [];
    private readonly IReadOnlyList<GamemodeInfo> _gamemodes;

    /// <summary>Creates a simulation.</summary>
    /// <param name="runtimeFactory">Creates the Lua states.</param>
    /// <param name="request">What to run.</param>
    public GameSimulation(ILuaRuntimeFactory runtimeFactory, ScriptRequest request)
    {
        if (request is { SimulateClients: true, Realm: ScriptRealm.Client })
        {
            throw new ArgumentException("Only a server can have clients.", nameof(request));
        }

        _runtimeFactory = runtimeFactory;
        _request = request;
        _log = new SimulationLog(request.Limits);
        _luaFiles = CreateLuaMount(request);
        _gamemodes = request.Server is { } server ? GamemodeManifests.Read(server.Directory) : [];
        var transport = request.SimulateClients
            ? _network.ServerSide
            : new GMod.Networking.Transport.DisconnectedTransport();
        _host = new SimulatedMachine(runtimeFactory, request, request.Realm, _luaFiles, transport, _gamemodes, _strings);
    }

    /// <summary>Runs everything. Call it once.</summary>
    public LuaExecutionResult Run()
    {
        if (_request.Server is { } server)
        {
            var map = ReadMap(server);
            _log.Add(_host.Execute(() => _host.Environment.Game.Start(
                server.Gamemode,
                () => _host.Environment.LoadMap(map))));
        }

        if (_log.CanContinue)
        {
            _log.Add(_host.RunScript());
        }

        // A server runs before anyone can join it: what the game delays to its first tick happens first.
        if (_log.CanContinue && _request.Server is not null)
        {
            _log.Add(_host.Execute(() => _host.Environment.Timers.Advance(_host.Environment.Timers.TickInterval.TotalSeconds)));
        }

        for (var i = 0; i < _request.Players.Count && _log.CanContinue; i++)
        {
            Connect(new PlayerProfile(_request.Players[i], new SteamId((uint)i + 1)));
            Exchange();
        }

        if (_log.CanContinue && _request.AdvanceSeconds > 0)
        {
            Advance(_request.AdvanceSeconds);
        }

        return _log.ToResult();
    }

    public void Dispose()
    {
        _clients.ForEach(client => client.Dispose());
        _host.Dispose();
    }

    private static IFileMount CreateLuaMount(ScriptRequest request) => request switch
    {
        { Server: { } server } => ServerDirectory.CreateLuaMount(server.Directory),
        { IncludeRoot: { } root } => new DirectoryFileMount(root, ".lua"),
        _ => new EmptyFileMount(),
    };

    /// <summary>Reads the entities of the map, if the server has it. Without them, the map is empty.</summary>
    private IReadOnlyList<MapEntity> ReadMap(ServerRequest server)
    {
        var mapName = _host.Environment.MapName;
        if (ServerDirectory.FindMap(server.Directory, mapName) is not { } path)
        {
            _log.Warn($"the server does not have the map '{mapName}': it has no entities");
            return [];
        }

        try
        {
            return BspEntityReader.Read(path);
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException)
        {
            _log.Warn($"the entities of the map '{mapName}' cannot be read: {exception.Message}");
            return [];
        }
    }

    private void Connect(PlayerProfile profile) => _log.Add(_host.Execute(() =>
    {
        var players = _host.Environment.Players;
        var player = players.Connect(profile);
        if (_request.Realm == ScriptRealm.Client)
        {
            players.Local ??= player;
        }
    }));

    private void Advance(double seconds)
    {
        if (!_request.SimulateClients)
        {
            _log.Add(_host.Execute(() => _host.Environment.Timers.Advance(seconds)));
            return;
        }

        // Messages arrive between two ticks.
        var tick = _host.Environment.Timers.TickInterval.TotalSeconds;
        for (var i = 0L; i * tick < seconds && _log.CanContinue; i++)
        {
            var step = Math.Min(tick, seconds - (i * tick));
            _log.Add(_host.Execute(() => _host.Environment.Timers.Advance(step)));
            _clients.ForEach(client => client.Advance(step));
            SynchronizePlayers();
            DeliverMessages();
            _log.CheckLimits();
        }
    }

    /// <summary>Lets the server and its clients answer each other.</summary>
    private void Exchange()
    {
        if (!_request.SimulateClients)
        {
            return;
        }

        var hasMessages = true;
        for (var i = 0; i < MaxExchanges && hasMessages && _log.CanContinue; i++)
        {
            SynchronizePlayers();
            hasMessages = DeliverMessages();
            _log.CheckLimits();
        }
    }

    /// <summary>Starts the clients of new players, stops those of the players who left, and updates the others.</summary>
    private void SynchronizePlayers()
    {
        foreach (var gone in _clients.Where(client => client.Player.IsRemoved).ToArray())
        {
            _clients.Remove(gone);
            gone.Dispose();
        }

        var players = _host.Environment.Players.All;
        _clients.ForEach(client => client.Synchronize(players));
        foreach (var player in players.Where(player => !player.Profile.IsBot && FindClient(player) is null))
        {
            var machine = new SimulatedMachine(
                _runtimeFactory,
                _request,
                ScriptRealm.Client,
                _luaFiles,
                _network.CreateClientSide(player),
                _gamemodes,
                _strings);
            var client = new SimulatedClient(player, machine, _log);
            _clients.Add(client);
            client.Load(_request, players);
        }
    }

    /// <returns>Whether there were messages.</returns>
    private bool DeliverMessages()
    {
        var deliveries = _network.TakePending();
        foreach (var (player, message, isToServer) in deliveries.Where(delivery => !delivery.Player.IsRemoved))
        {
            if (!isToServer)
            {
                FindClient(player)?.Receive(message);
            }
            else if (_log.CanContinue)
            {
                _log.Add(_host.Execute(() => _host.Environment.Network.Receive(message, player)));
            }
        }

        return deliveries.Count > 0;
    }

    private SimulatedClient? FindClient(GamePlayer player) => _clients.Find(client => client.Player == player);
}
