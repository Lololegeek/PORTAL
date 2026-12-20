using System.CommandLine;
using Portal.Runtime.Abstractions;

namespace Portal.CLI.Commands;

/// <summary>The option that selects the side scripts run on.</summary>
internal static class RealmOption
{
    public static Option<ScriptRealm> Create() => new("--realm")
    {
        Description = "Side to run on, which sets the SERVER and CLIENT globals.",
        DefaultValueFactory = _ => ScriptRealm.Server,
    };
}
