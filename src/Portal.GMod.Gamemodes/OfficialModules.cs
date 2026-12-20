using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Gamemodes;

/// <summary>
/// Loads the modules that Garry's Mod always requires and that PORTAL does not replace. They belong to Facepunch, so
/// PORTAL runs those of the server and contains none.
/// </summary>
internal sealed class OfficialModules(IScriptFiles files, EngineEvents events, ScriptRealm realm)
{
    private static readonly string[] _shared =
    [
        "saverestore", "player_manager", "numpad", "undo", "cleanup", "duplicator", "constraint", "construct",
        "usermessage", "http", "properties", "widget", "cookie", "utf8", "drive",
    ];

    private static readonly string[] _server = ["ai_task", "ai_schedule"];

    private static readonly string[] _client =
    [
        "draw", "markup", "effects", "halo", "killicon", "spawnmenu", "controlpanel", "presets", "menubar",
        "matproxy", "search",
    ];

    /// <summary>Loads the modules that the server has. Errors are reported.</summary>
    public void Load(ILuaExecutionContext context)
    {
        if (!context.GetGlobal("require").TryGetFunction(out var require))
        {
            return;
        }

        foreach (var name in _shared.Concat(realm == ScriptRealm.Server ? _server : _client))
        {
            if (files.Exists($"includes/modules/{name}.lua"))
            {
                events.Invoke(require, null, ScriptValue.FromText(name));
            }
        }
    }
}
