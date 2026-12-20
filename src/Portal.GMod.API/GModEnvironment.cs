using Portal.GMod.API.Catalog;
using Portal.GMod.API.Libraries;
using Portal.GMod.API.Modules;
using Portal.GMod.Files.Libraries;
using Portal.GMod.Hooks;
using Portal.GMod.Json;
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
            new UnsupportedApiLibrary(ApiCatalog.Default, metaTables),
        ];
    }

    /// <summary>The hooks registered by scripts.</summary>
    public HookRegistry Hooks => _hooks.Registry;

    /// <summary>The files that <c>AddCSLuaFile</c> marked for clients, in order.</summary>
    public IReadOnlyList<string> ClientFiles => _clientFiles.Names;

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
