using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>Starts a game the way Garry's Mod does: modules, autorun files, gamemode, weapons, entities, then events.</summary>
public sealed class GameSession
{
    private readonly IScriptFiles _files;
    private readonly OfficialModules _modules;
    private readonly GamemodeLoader _gamemodes;
    private readonly ScriptedClassLoader _classes;
    private readonly EngineEvents _events;
    private readonly TimerScheduler _scheduler;
    private readonly string _autorunDirectory;
    private ILuaExecutionContext? _context;

    internal GameSession(
        IScriptFiles files,
        GamemodeLoader gamemodes,
        ScriptedClassLoader classes,
        EngineEvents events,
        TimerScheduler scheduler,
        ScriptRealm realm)
    {
        _files = files;
        _modules = new OfficialModules(files, events, realm);
        _gamemodes = gamemodes;
        _classes = classes;
        _events = events;
        _scheduler = scheduler;
        _autorunDirectory = realm == ScriptRealm.Server ? "autorun/server" : "autorun/client";
    }

    /// <summary>The name of the gamemode, or <c>base</c> before the start.</summary>
    public string GamemodeName { get; private set; } = GamemodeLoader.BaseName;

    /// <summary>Whether the game has started.</summary>
    public bool IsStarted { get; private set; }

    /// <summary>Starts the game. Call it once, while the runtime executes. Lua errors are reported.</summary>
    /// <param name="gamemodeName">The name of the directory of the gamemode.</param>
    /// <param name="createEntities">Creates the entities of the map, which do not exist before.</param>
    /// <exception cref="InvalidOperationException">The game has already started.</exception>
    /// <exception cref="LuaExecutionException">The gamemode does not exist.</exception>
    public void Start(string gamemodeName, Action? createEntities = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gamemodeName);
        if (IsStarted)
        {
            throw new InvalidOperationException("The game has already started.");
        }

        IsStarted = true;
        _modules.Load(_context!);
        _gamemodes.Load(GamemodeLoader.BaseName);
        RunAutorunFiles("autorun");
        RunAutorunFiles(_autorunDirectory);

        GamemodeName = gamemodeName.ToLowerInvariant();
        _events.Fire("PreGamemodeLoaded");
        if (!_gamemodes.Load(GamemodeName))
        {
            throw new LuaExecutionException(LuaErrorKind.Runtime, $"the gamemode '{GamemodeName}' cannot start");
        }

        _context!.SetGlobal("GAMEMODE", _events.CallLibrary("gamemode", "Get", ScriptValue.FromText(GamemodeName)));
        _events.Fire("OnGamemodeLoaded");
        LoadClasses();
        _events.Fire("PostGamemodeLoaded");
        _events.Fire("Initialize");
        createEntities?.Invoke();
        _events.Fire("InitPostEntity");
        ScheduleTick();
    }

    internal void Install(ILuaExecutionContext context)
    {
        _context = context;
        GamemodeName = GamemodeLoader.BaseName;
        IsStarted = false;
    }

    private void RunAutorunFiles(string directory)
    {
        foreach (var file in _files.ListFiles(directory))
        {
            _events.TryRun(() => _files.Run(_context!, $"{directory}/{file}"));
        }
    }

    /// <summary>Loads the classes of each gamemode, starting with the base, then those of the addons.</summary>
    private void LoadClasses()
    {
        foreach (var name in _gamemodes.Loaded)
        {
            _classes.Load(_context!, $"{name}/entities/");
        }

        _classes.Load(_context!, string.Empty);
        _events.CallLibrary("weapons", "OnLoaded");
        _events.CallLibrary("scripted_ents", "OnLoaded");
    }

    private void ScheduleTick() => _scheduler.CreateSimple(0, () =>
    {
        _events.Fire("Think");
        _events.Fire("Tick");
        ScheduleTick();
        return true;
    });
}
