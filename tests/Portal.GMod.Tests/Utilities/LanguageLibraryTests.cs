using Portal.GMod.API;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Utilities;

public sealed class LanguageLibraryTests
{
    [Fact]
    public void Clients_know_the_phrases_that_scripts_add()
    {
        using var fixture = new GModFixture(new GModEnvironmentOptions { Realm = ScriptRealm.Client, AllowSimulation = true });

        var output = fixture.Run(
            """
            language.Add("tool.cool.name", "The really cool tool")
            print(language.GetPhrase("#tool.cool.name"), language.GetPhrase("tool.cool.name"), language.GetPhrase("missing"))
            print(engine.IsPlayingDemo(), engine.IsRecordingDemo())
            """).ThrowIfFailed().Output;

        Assert.Equal(["The really cool tool\tThe really cool tool\tmissing", "false\tfalse"], output);
    }

    [Fact]
    public void Servers_have_no_language_library()
    {
        Assert.Equal(["nil"], GModFixture.Output("print(language)"));
    }
}
