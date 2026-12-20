using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>Provides gamemodes. Install it after the hooks and the script helpers.</summary>
public sealed class GamemodeLibrary : ILuaLibrary
{
    private static readonly string[] _scripts = ["gamemode.lua"];

    private readonly EngineEvents _events = new();
    private readonly GamemodeLoader _loader;

    /// <summary>Creates the library.</summary>
    /// <param name="files">The Lua files of the server.</param>
    /// <param name="scheduler">The scheduler that owns the virtual clock.</param>
    /// <param name="realm">The side scripts run on.</param>
    public GamemodeLibrary(IScriptFiles files, TimerScheduler scheduler, ScriptRealm realm)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(scheduler);
        _loader = new GamemodeLoader(files, _events, realm);
        Session = new GameSession(files, _loader, new ScriptedClassLoader(files, _events, realm), _events, scheduler, realm);
    }

    /// <summary>Starts the server with a gamemode.</summary>
    public GameSession Session { get; }

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _events.Install(context);
        _loader.Install(context);
        Session.Install(context);
        context.Register("DeriveGamemode", arguments =>
        {
            _loader.Derive(LuaText.Decode(arguments.GetString(0)));
            return [];
        });
        context.Register("engine.ActiveGamemode", _ => [ScriptValue.FromText(Session.GamemodeName)]);
        EmbeddedScripts.Run(context, typeof(GamemodeLibrary).Assembly, _scripts);
    }
}
