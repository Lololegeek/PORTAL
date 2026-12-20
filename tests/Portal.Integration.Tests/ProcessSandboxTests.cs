namespace Portal.Integration.Tests;

/// <summary>Scripts that the in-process limits cannot stop on their own.</summary>
public sealed class ProcessSandboxTests
{
    private const int LimitExceeded = 3;

    [Fact]
    public async Task Infinite_loop_is_stopped()
    {
        var result = await CliRunner.RunAsync(
            "runtime", "run", CliRunner.Sample("sandbox/infinite_loop.lua"), "--max-instructions", "1000000");

        Assert.Equal(LimitExceeded, result.ExitCode);
        Assert.Contains("instruction limit", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Process_blocked_inside_one_engine_call_is_killed()
    {
        // Exponential backtracking happens in a single string.find call, where no instruction is counted.
        using var script = new TemporaryScript("string.find(('a'):rep(40), ('a*'):rep(40) .. 'b')");

        var result = await CliRunner.RunAsync("runtime", "run", script.FilePath, "--timeout", "1");

        Assert.Equal(LimitExceeded, result.ExitCode);
        Assert.Contains("killed", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("local t = {} for i = 1, 1e9 do t[i] = ('x'):rep(1000) .. i end")]
    [InlineData("local s = 'x' while true do s = s .. s end")]
    public async Task Heap_exhaustion_is_contained(string source)
    {
        using var script = new TemporaryScript(source);

        var result = await CliRunner.RunAsync("runtime", "run", script.FilePath, "--max-memory", "64");

        Assert.Equal(LimitExceeded, result.ExitCode);
    }
}
