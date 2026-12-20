using Portal.GMod.Hooks;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>Loads gamemodes and those they derive from.</summary>
internal sealed class GamemodeLoader(IScriptFiles files, EngineEvents events, ScriptRealm realm)
{
    /// <summary>The gamemode every other one derives from.</summary>
    public const string BaseName = "base";

    private static readonly ScriptValue _derivedFrom = ScriptValue.FromText("DerivedFrom");
    private static readonly string[] _embeddedBase = ["base.lua"];

    private readonly List<string> _loaded = [];
    private readonly Stack<string> _loading = new();
    private readonly string _entryFile = realm == ScriptRealm.Server ? "init.lua" : "cl_init.lua";
    private ILuaExecutionContext? _context;

    /// <summary>The loaded gamemodes. A gamemode comes after the one it derives from.</summary>
    public IReadOnlyList<string> Loaded => _loaded;

    public void Install(ILuaExecutionContext context)
    {
        _context = context;
        _loaded.Clear();
        _loading.Clear();
    }

    /// <summary>Makes the gamemode being loaded derive from another, which is loaded first if needed.</summary>
    public void Derive(string name)
    {
        if (_context!.GetGlobal("GM").TryGetTable(out var gamemode))
        {
            gamemode[_derivedFrom] = ScriptValue.FromText(name);
        }

        if (_loading.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            throw new LuaExecutionException(LuaErrorKind.Runtime, $"the gamemode '{name}' derives from itself");
        }

        Load(name);
    }

    /// <summary>Loads and registers a gamemode, unless it is loaded already. Errors are reported.</summary>
    /// <returns>Whether the gamemode exists.</returns>
    public bool Load(string name)
    {
        if (_loaded.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            return true;
        }

        var path = $"{name}/gamemode/{_entryFile}";
        var exists = files.Exists(path);
        if (!exists && name != BaseName)
        {
            _context!.ReportError(new LuaError(LuaErrorKind.Runtime, $"couldn't load gamemode '{name}': '{path}' not found"));
            return false;
        }

        var previous = _context!.GetGlobal("GM");
        var gamemode = CreateTable(name);
        _context.SetGlobal("GM", ScriptValue.FromTable(gamemode));
        _loading.Push(name);
        events.TryRun(() =>
        {
            if (exists)
            {
                files.Run(_context, path);
            }
            else
            {
                EmbeddedScripts.Run(_context, typeof(GamemodeLoader).Assembly, _embeddedBase);
            }
        });
        _loading.Pop();

        // The file may have replaced the table.
        var result = _context.GetGlobal("GM").TryGetTable(out var final) ? final : gamemode;
        var derived = result[_derivedFrom].IsNil ? ScriptValue.FromText(BaseName) : result[_derivedFrom];
        events.CallLibrary("gamemode", "Register", ScriptValue.FromTable(result), ScriptValue.FromText(name), derived);
        _context.SetGlobal("GM", previous);
        _loaded.Add(name);
        return true;
    }

    private ILuaTable CreateTable(string name)
    {
        var gamemode = _context!.CreateTable();
        gamemode[ScriptValue.FromText("Folder")] = ScriptValue.FromText($"gamemodes/{name}");
        gamemode[ScriptValue.FromText("FolderName")] = ScriptValue.FromText(name);
        return gamemode;
    }
}
