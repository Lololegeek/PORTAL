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
    private readonly IReadOnlyList<GamemodeInfo> _installed;
    private readonly ScriptRealm _realm;

    /// <summary>Creates the library.</summary>
    /// <param name="files">The Lua files of the server.</param>
    /// <param name="scheduler">The scheduler that owns the virtual clock.</param>
    /// <param name="installed">The gamemodes of the server, for <c>engine.GetGamemodes</c>.</param>
    /// <param name="realm">The side scripts run on.</param>
    public GamemodeLibrary(
        IScriptFiles files,
        TimerScheduler scheduler,
        IReadOnlyList<GamemodeInfo> installed,
        ScriptRealm realm)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(scheduler);
        ArgumentNullException.ThrowIfNull(installed);
        _installed = installed;
        _realm = realm;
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
        // PORTAL does not list the mounted addons yet, so the list is empty.
        context.Register("engine.GetAddons", _ => [ScriptValue.FromTable(context.CreateTable())]);
        if (_realm == ScriptRealm.Client)
        {
            // Demos are recorded and played by a game client; a simulated one does neither.
            context.Register("engine.IsPlayingDemo", _ => [ScriptValue.FromBoolean(false)]);
            context.Register("engine.IsRecordingDemo", _ => [ScriptValue.FromBoolean(false)]);
        }

        context.Register("engine.GetGamemodes", _ =>
        {
            var list = context.CreateTable();
            for (var i = 0; i < _installed.Count; i++)
            {
                var gamemode = _installed[i];
                var entry = context.CreateTable();
                entry[ScriptValue.FromText("name")] = ScriptValue.FromText(gamemode.Name);
                entry[ScriptValue.FromText("title")] = ScriptValue.FromText(gamemode.Title);
                entry[ScriptValue.FromText("maps")] = ScriptValue.FromText(gamemode.Maps);
                entry[ScriptValue.FromText("menusystem")] = ScriptValue.FromBoolean(gamemode.HasMenuSystem);
                entry[ScriptValue.FromText("workshopid")] = ScriptValue.FromText(gamemode.WorkshopId);
                list[ScriptValue.FromNumber(i + 1)] = ScriptValue.FromTable(entry);
            }

            return [ScriptValue.FromTable(list)];
        });
        EmbeddedScripts.Run(context, typeof(GamemodeLibrary).Assembly, _scripts);
    }
}
