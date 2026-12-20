using Portal.GMod.API.Catalog;
using Portal.GMod.API.Libraries;
using Portal.GMod.API.Modules;
using Portal.GMod.Entities;
using Portal.GMod.Entities.Management;
using Portal.GMod.Files.Libraries;
using Portal.GMod.Gamemodes;
using Portal.GMod.Hooks;
using Portal.GMod.Json;
using Portal.GMod.Networking;
using Portal.GMod.Syntax;
using Portal.GMod.Timers;
using Portal.GMod.Types;
using Portal.GMod.Types.MetaTables;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API;

/// <summary>The Garry's Mod compatibility layer of one runtime. Create one instance per runtime.</summary>
public sealed class GModEnvironment
{
    private readonly HookLibrary _hooks = new();
    private readonly ClientFileLibrary _clientFiles;
    private readonly EntityLibrary _entities;
    private readonly NetworkLibrary _network;
    private readonly GamemodeLibrary _gamemodes;
    private readonly IReadOnlyList<ILuaLibrary> _libraries;

    /// <summary>Creates the compatibility layer.</summary>
    /// <param name="options">The configuration.</param>
    public GModEnvironment(GModEnvironmentOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        Timers = new TimerScheduler(options.TickInterval);
        var metaTables = new MetaTableRegistry();
        var geometry = new GeometryLibrary(metaTables);
        var files = new FileTracker();
        _clientFiles = new ClientFileLibrary(options.Realm, options.ModuleResolver, files);
        _entities = new EntityLibrary(options.World, Timers, geometry, metaTables, options.Realm);
        _network = new NetworkLibrary(
            options.NetworkStrings,
            options.NetworkTransport,
            _entities.Players,
            geometry,
            options.Realm);
        _gamemodes = new GamemodeLibrary(
            new ScriptFiles(options.LuaFiles, options.ModuleResolver, files),
            Timers,
            options.Realm);
        _libraries =
        [
            new RealmLibrary(options.Realm),
            new MetaTableLibrary(metaTables),
            geometry,
            new JsonLibrary(geometry),
            new FileLibrary(options.LuaFiles, options.DataFiles, metaTables),
            new BitLibrary(),
            new ConsoleLibrary(),
            new ValidityLibrary(),
            new TimeLibrary(Timers),
            new TimerLibrary(Timers, options.AllowSimulation),
            _hooks,
            new IncludeLibrary(options.ModuleResolver, files),
            _clientFiles,
            new ScriptLibrary(),
            _entities,
            _network,
            _gamemodes,
            new UnsupportedApiLibrary(ApiCatalog.Default, metaTables, options.Realm),
        ];
    }

    /// <summary>The hooks registered by scripts.</summary>
    public HookRegistry Hooks => _hooks.Registry;

    /// <summary>The files that <c>AddCSLuaFile</c> marked for clients, in order.</summary>
    public IReadOnlyList<string> ClientFiles => _clientFiles.Names;

    /// <summary>The entities.</summary>
    public EntityManager Entities => _entities.Entities;

    /// <summary>The players. Use it to make some join the server.</summary>
    public PlayerManager Players => _entities.Players;

    /// <summary>Receives the messages of the other side.</summary>
    public NetworkEndpoint Network => _network.Endpoint;

    /// <summary>The game. Start it to load a gamemode and the addons.</summary>
    public GameSession Game => _gamemodes.Session;

    /// <summary>The timers and the virtual clock.</summary>
    public TimerScheduler Timers { get; }

    /// <summary>Configures a runtime that understands GLua syntax and provides the Garry's Mod libraries.</summary>
    /// <param name="limits">The limits applied to each execution.</param>
    public LuaRuntimeOptions CreateRuntimeOptions(LuaExecutionLimits limits) => new()
    {
        Limits = limits,
        SourceTransformer = new GLuaTranslator(),
        Libraries = _libraries,
    };
}
