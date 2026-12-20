namespace Portal.GMod.Commands.Variables;

/// <summary>The variables that the game creates itself and that scripts commonly read.</summary>
internal static class EngineVariables
{
    public static IReadOnlyDictionary<string, string> Defaults { get; } = new Dictionary<string, string>
    {
        ["developer"] = "0",
        ["gmod_language"] = "en",
        ["host_timescale"] = "1",
        ["hostname"] = "Garry's Mod",
        ["mp_falldamage"] = "0",
        ["physgun_DampingFactor"] = "0.8",
        ["sv_airaccelerate"] = "10",
        ["sv_allowcslua"] = "0",
        ["sv_alltalk"] = "0",
        ["sv_cheats"] = "0",
        ["sv_gravity"] = "600",
        ["sv_password"] = string.Empty,
        ["sv_sticktoground"] = "1",
    };
}
