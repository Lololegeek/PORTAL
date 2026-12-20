using Portal.GMod.API.Catalog;
using Portal.GMod.API.Libraries;
using Portal.GMod.Hooks;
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
    private readonly IReadOnlyList<ILuaLibrary> _libraries;

    /// <summary>Creates the compatibility layer.</summary>
    /// <param name="options">The configuration.</param>
    public GModEnvironment(GModEnvironmentOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        Timers = new TimerScheduler(options.TickInterval);
        var metaTables = new MetaTableRegistry();
        _libraries =
        [
            new MetaTableLibrary(metaTables),
            new GeometryLibrary(metaTables),
            new BitLibrary(),
            new ConsoleLibrary(),
            new ValidityLibrary(),
            new TimeLibrary(Timers),
            new TimerLibrary(Timers, options.AllowSimulation),
            _hooks,
            new IncludeLibrary(options.ModuleResolver),
            new ScriptLibrary(),
            new UnsupportedApiLibrary(ApiCatalog.Default, metaTables),
        ];
    }

    /// <summary>The hooks registered by scripts.</summary>
    public HookRegistry Hooks => _hooks.Registry;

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
