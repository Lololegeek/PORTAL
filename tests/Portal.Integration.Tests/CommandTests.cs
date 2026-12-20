using System.Text.Json;

namespace Portal.Integration.Tests;

public sealed class CommandTests
{
    [Fact]
    public async Task Doctor_succeeds()
    {
        var result = await CliRunner.RunAsync("doctor");

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("FAILED", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Runtime_info_describes_the_engine()
    {
        var result = await CliRunner.RunAsync("runtime", "info", "--json");

        using var json = JsonDocument.Parse(result.Output);
        Assert.Equal("Lua-CSharp", json.RootElement.GetProperty("engine").GetProperty("name").GetString());
    }

    [Fact]
    public async Task Samples_pass_as_tests()
    {
        var result = await CliRunner.RunAsync("runtime", "test", CliRunner.Sample("lua"));

        Assert.Contains("8 of 8 passed", result.Output, StringComparison.Ordinal);
        Assert.Equal(0, result.ExitCode);
    }

    [Fact]
    public async Task Unexpected_output_fails_the_test()
    {
        using var script = new TemporaryScript("print('actual')");
        await File.WriteAllTextAsync(
            Path.ChangeExtension(script.FilePath, ".expected.txt"),
            "expected\n",
            TestContext.Current.CancellationToken);

        var result = await CliRunner.RunAsync("runtime", "test", script.DirectoryPath);

        Assert.Contains("line 1: expected 'expected', got 'actual'", result.Output, StringComparison.Ordinal);
        Assert.Equal(1, result.ExitCode);
    }

    [Fact]
    public async Task Compatibility_commands_read_the_catalog()
    {
        var inspect = await CliRunner.RunAsync("compatibility", "inspect", "Entity:GetPhysicsObject");
        var list = await CliRunner.RunAsync("compatibility", "list", "--status", "tested", "--json");

        Assert.Contains("NotStarted", inspect.Output, StringComparison.Ordinal);
        using var json = JsonDocument.Parse(list.Output);
        Assert.All(
            json.RootElement.EnumerateArray(),
            entry => Assert.Equal("tested", entry.GetProperty("status").GetString()));
    }
}
