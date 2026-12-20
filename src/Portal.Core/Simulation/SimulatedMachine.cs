using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Files.Mounts;
using Portal.GMod.Gamemodes;
using Portal.GMod.Networking;
using Portal.GMod.Networking.Transport;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Simulation;

/// <summary>A server or a client, with its own Lua state.</summary>
internal sealed class SimulatedMachine : IDisposable
{
    private readonly ScriptRequest _request;
    private readonly ILuaRuntime _runtime;

    /// <summary>Creates a machine.</summary>
    /// <param name="runtimeFactory">Creates the Lua state.</param>
    /// <param name="request">What to run.</param>
    /// <param name="realm">The side scripts run on.</param>
    /// <param name="luaFiles">The files that scripts can read.</param>
    /// <param name="transport">The connection to the other side.</param>
    /// <param name="gamemodes">The gamemodes of the server.</param>
    /// <param name="strings">The message names of the server, or <see langword="null"/> to start a new list.</param>
    public SimulatedMachine(
        ILuaRuntimeFactory runtimeFactory,
        ScriptRequest request,
        ScriptRealm realm,
        IFileMount luaFiles,
        INetworkTransport transport,
        IReadOnlyList<GamemodeInfo> gamemodes,
        NetworkStringTable? strings = null)
    {
        _request = request;

        // The data directory belongs to the machine that the request describes, not to the clients around it.
        var dataDirectory = realm == request.Realm ? request.DataDirectory : null;
        Environment = new GModEnvironment(new GModEnvironmentOptions
        {
            Realm = realm,
            AllowSimulation = true,
            World = CreateWorld(request.Players.Count),
            ModuleResolver = new MountModuleResolver(luaFiles),
            LuaFiles = luaFiles,
            DataFiles = dataDirectory is null ? new MemoryFileMount() : new WritableDirectoryMount(dataDirectory),
            NetworkTransport = transport,
            NetworkStrings = strings ?? new NetworkStringTable(),
            InstalledGamemodes = gamemodes,
        });
        _runtime = runtimeFactory.Create(Environment.CreateRuntimeOptions(request.Limits));
    }

    public GModEnvironment Environment { get; }

    public LuaExecutionResult Execute(Action action) => _runtime.Execute(action);

    /// <summary>Runs the script of the request.</summary>
    public LuaExecutionResult RunScript() => _runtime.Run(_request.Name, _request.Source);

    public void Dispose() => _runtime.Dispose();

    /// <summary>Creates a world with enough slots for the players.</summary>
    private static SimulatedWorld CreateWorld(int playerCount)
    {
        var world = new SimulatedWorld();
        return playerCount > world.MaxPlayers ? new SimulatedWorld { MaxPlayers = playerCount } : world;
    }
}
