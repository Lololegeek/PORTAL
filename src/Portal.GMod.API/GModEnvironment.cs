using Portal.GMod.API.Catalog;
using Portal.GMod.API.Libraries;
using Portal.GMod.API.Modules;
using Portal.GMod.Commands;
using Portal.GMod.Commands.Commands;
using Portal.GMod.Commands.Variables;
using Portal.GMod.Database;
using Portal.GMod.Entities;
using Portal.GMod.Entities.Effects;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Files.Libraries;
using Portal.GMod.Gamemodes;
using Portal.GMod.Hooks;
using Portal.GMod.Json;
using Portal.GMod.Networking;
using Portal.GMod.Syntax;
using Portal.GMod.Timers;
using Portal.GMod.Types;
using Portal.GMod.Types.Enums;
using Portal.GMod.Types.Materials;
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
    private readonly IWorld _world;
    private readonly CommandLibrary _commands;
    private readonly NetworkLibrary _network;
    private readonly GamemodeLibrary _gamemodes;
    private readonly ResourceLibrary _resources;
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
        _world = options.World;
        _entities = new EntityLibrary(options.World, Timers, geometry, metaTables, options.Realm);
        _resources = new ResourceLibrary(options.Realm);
        _commands = new CommandLibrary(metaTables, Timers, _entities, options.Realm);
        _network = new NetworkLibrary(
            options.NetworkStrings,
            options.NetworkTransport,
            _entities.Players,
            geometry,
            _entities.Entities,
            metaTables,
            options.Realm);
        _gamemodes = new GamemodeLibrary(
            new ScriptFiles(options.LuaFiles, options.ModuleResolver, files),
            Timers,
            options.InstalledGamemodes,
            options.Realm);
        _libraries =
        [
            new RealmLibrary(options.Realm),
            new EnumLibrary(options.Realm),
            new MetaTableLibrary(metaTables),
            new MaterialLibrary(metaTables),
            geometry,
            new JsonLibrary(geometry),
            new FileLibrary(options.LuaFiles, options.DataFiles, metaTables),
            new BitLibrary(),
            new ConsoleLibrary(options.Realm),
            new SystemLibrary(),
            new LanguageLibrary(options.Realm),
            new SoundLibrary(),
            new ValidityLibrary(),
            new TimeLibrary(Timers),
            new TimerLibrary(Timers, options.AllowSimulation),
            _hooks,
            new GameEventLibrary(),
            new IncludeLibrary(options.ModuleResolver, files),
            _clientFiles,
            _resources,
            new ScriptLibrary(),
            new ChecksumLibrary(),
            _entities,
            _commands,
            new DatabaseLibrary(),
            _network,
            _gamemodes,
            new CompileLibrary(options.ModuleResolver),
            new RequireLibrary(options.ModuleResolver, files),
            new UnsupportedApiLibrary(ApiCatalog.Default, metaTables, options.Realm),
        ];
    }

    /// <summary>The hooks registered by scripts.</summary>
    public HookRegistry Hooks => _hooks.Registry;

    /// <summary>The files that <c>AddCSLuaFile</c> marked for clients, in order.</summary>
    public IReadOnlyList<string> ClientFiles => _clientFiles.Names;

    /// <summary>The files that <c>resource.AddFile</c> marked for clients, in order.</summary>
    public IReadOnlyList<string> ResourceFiles => _resources.Files;

    /// <summary>The Workshop items that <c>resource.AddWorkshop</c> marked for clients, in order.</summary>
    public IReadOnlyList<string> WorkshopItems => _resources.WorkshopItems;

    /// <summary>The entities.</summary>
    public EntityManager Entities => _entities.Entities;

    /// <summary>The effects that scripts dispatched with <c>util.Effect</c>, oldest first. Nothing draws them.</summary>
    public IReadOnlyList<DispatchedEffect> DispatchedEffects => _entities.DispatchedEffects;

    /// <summary>The name of the map.</summary>
    public string MapName => _world.MapName;

    /// <summary>Creates the entities of the map. Call it while the runtime executes, from the start of the game.</summary>
    /// <param name="map">The entities, in the order of the map file.</param>
    public void LoadMap(IReadOnlyList<MapEntity> map) => _entities.LoadMap(map);

    /// <summary>The players. Use it to make some join the server.</summary>
    public PlayerManager Players => _entities.Players;

    /// <summary>The console variables.</summary>
    public ConsoleVariableTable ConsoleVariables => _commands.Variables;

    /// <summary>Runs console commands.</summary>
    public CommandConsole Console => _commands.Console;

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
