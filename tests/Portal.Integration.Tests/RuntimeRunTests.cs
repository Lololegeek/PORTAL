using System.Text.Json;

namespace Portal.Integration.Tests;

public sealed class RuntimeRunTests
{
    [Theory]
    [InlineData]
    [InlineData("--in-process")]
    public async Task Demonstration_script_prints_the_documented_output(params string[] options)
    {
        var result = await CliRunner.RunAsync(["runtime", "run", CliRunner.Sample("lua/hello.lua"), .. options]);

        Assert.Equal(
            "PORTAL runtime initialized\nGMod hook compatibility works\nTimer executed\n",
            result.Output);
        Assert.Equal(0, result.ExitCode);
    }

    [Fact]
    public async Task Script_error_goes_to_stderr_with_exit_code_1()
    {
        using var script = new TemporaryScript("print('é')\nerror('boom')", "métier.lua");

        var result = await CliRunner.RunAsync("runtime", "run", script.FilePath);

        Assert.Equal(new CliResult(1, "é\n", "runtime error: métier.lua:2: boom\n"), result);
    }

    [Fact]
    public async Task Failing_timer_makes_the_run_fail()
    {
        using var script = new TemporaryScript("timer.Simple(1, function() error('late') end)");

        Assert.Equal(0, (await CliRunner.RunAsync("runtime", "run", script.FilePath)).ExitCode);
        Assert.Equal(1, (await CliRunner.RunAsync("runtime", "run", script.FilePath, "--advance", "1")).ExitCode);
    }

    [Fact]
    public async Task Unsupported_api_is_explicit_in_json()
    {
        var result = await CliRunner.RunAsync(
            "runtime", "run", CliRunner.Sample("sandbox/unsupported_api.lua"), "--json");

        using var json = JsonDocument.Parse(result.Output);
        Assert.Equal("unsupportedApi", json.RootElement.GetProperty("error").GetProperty("kind").GetString());
        Assert.Equal(1, result.ExitCode);
    }

    [Fact]
    public async Task Script_can_include_its_neighbours()
    {
        using var script = new TemporaryScript("include('lib.lua')");
        await File.WriteAllTextAsync(
            Path.Combine(script.DirectoryPath, "lib.lua"),
            "print('included')",
            TestContext.Current.CancellationToken);

        Assert.Equal("included\n", (await CliRunner.RunAsync("runtime", "run", script.FilePath)).Output);
    }

    [Theory]
    [InlineData("server", "true\tfalse\n")]
    [InlineData("client", "false\ttrue\n")]
    public async Task Realm_option_reaches_the_isolated_script(string realm, string expected)
    {
        using var script = new TemporaryScript("print(SERVER, CLIENT)");

        Assert.Equal(expected, (await CliRunner.RunAsync("runtime", "run", script.FilePath, "--realm", realm)).Output);
    }

    [Fact]
    public async Task Data_files_only_reach_the_disk_with_the_data_directory_option()
    {
        using var script = new TemporaryScript("print(file.Write('a.txt', 'x'), file.Read('script.lua', 'LUA') ~= nil)");
        var data = Path.Combine(script.DirectoryPath, "new", "data");

        Assert.Equal("true\ttrue\n", (await CliRunner.RunAsync("runtime", "run", script.FilePath)).Output);
        Assert.Equal([script.FilePath], Directory.GetFileSystemEntries(script.DirectoryPath));

        await CliRunner.RunAsync("runtime", "run", script.FilePath, "--data-dir", data);
        Assert.Equal("x", await File.ReadAllTextAsync(Path.Combine(data, "a.txt"), TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData]
    [InlineData("--in-process")]
    public async Task Players_join_after_the_script_and_before_the_timers(params string[] options)
    {
        using var script = new TemporaryScript(
            """
            hook.Add('PlayerInitialSpawn', 'welcome', function(ply) print(ply:Nick(), ply:SteamID()) end)
            timer.Simple(1, function() print(player.GetCount()) end)
            """);

        var result = await CliRunner.RunAsync(
            [
                "runtime", "run", script.FilePath,
                "--player", "Zoé", "--player", "Max Power", "--advance", "1", .. options,
            ]);

        Assert.Equal(new CliResult(0, "Zoé\tSTEAM_0:1:0\nMax Power\tSTEAM_0:0:1\n2\n", string.Empty), result);
    }

    [Fact]
    public async Task Verbose_logs_stay_out_of_the_output()
    {
        var result = await CliRunner.RunAsync("runtime", "run", CliRunner.Sample("lua/hello.lua"), "--verbose");

        Assert.StartsWith("PORTAL runtime initialized\n", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("info:", result.Output, StringComparison.Ordinal);
        Assert.Contains("info:", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("runtime", "run")]
    [InlineData("runtime", "run", "missing.lua")]
    [InlineData("runtime", "run", "missing.lua", "--timeout", "0")]
    [InlineData("runtime", "run", "missing.lua", "--realm", "menu")]
    [InlineData("runtime", "test", "missing-directory")]
    [InlineData("compatibility", "inspect", "unknown.Function")]
    [InlineData("migrate", "server")]
    public async Task Invalid_usage_has_exit_code_2(params string[] arguments)
    {
        var result = await CliRunner.RunAsync(arguments);

        Assert.Equal(2, result.ExitCode);
        Assert.NotEmpty(result.Error);
    }
}
