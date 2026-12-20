using Portal.GMod.API;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Timers;

public sealed class TimerLibraryTests
{
    [Fact]
    public void Simple_timer_runs_once()
    {
        Assert.Equal(["2"], GModFixture.Output(
            "timer.Simple(2, function() print(CurTime()) end) timer.Advance(1.9) timer.Advance(10)"));
    }

    [Fact]
    public void Repeating_timer_counts_down_its_repetitions()
    {
        const string Source = """
            timer.Create("t", 1, 3, function() print(CurTime(), timer.RepsLeft("t")) end)
            timer.Advance(10)
            print(timer.Exists("t"), timer.RepsLeft("t"), timer.TimeLeft("t"))
            """;

        Assert.Equal(["1\t2", "2\t1", "3\t0", "false\tnil\tnil"], GModFixture.Output(Source));
    }

    [Theory]
    [InlineData("Remove")]
    [InlineData("Destroy")]
    public void Removed_timer_never_runs(string function)
    {
        Assert.Equal(["false"], GModFixture.Output(
            $"timer.Create('t', 1, 0, print) timer.{function}('t') timer.Advance(5) print(timer.Exists('t'))"));
    }

    [Fact]
    public void Time_left_is_negative_while_paused()
    {
        const string Source = """
            timer.Create("t", 10, 1, print)
            timer.Advance(4)
            print(timer.TimeLeft("t"), timer.Pause("t"), timer.TimeLeft("t"))
            print(timer.Toggle("t"), timer.TimeLeft("t"), timer.UnPause("t"))
            """;

        Assert.Equal(["6\ttrue\t-6", "true\t6\tfalse"], GModFixture.Output(Source));
    }

    [Fact]
    public void Stop_rewinds_and_start_restarts()
    {
        const string Source = """
            timer.Create("t", 10, 1, print)
            timer.Advance(4)
            print(timer.Stop("t"), timer.TimeLeft("t"), timer.Start("t"), timer.TimeLeft("t"))
            """;

        Assert.Equal(["true\t-10\ttrue\t10"], GModFixture.Output(Source));
    }

    [Fact]
    public void Adjust_changes_only_what_is_given()
    {
        const string Source = """
            timer.Create("t", 10, 5, function() print("old") end)
            print(timer.Adjust("t", 1), timer.RepsLeft("t"))
            timer.Advance(1)
            print(timer.Adjust("t", 2, 1, function() print("new", CurTime()) end))
            timer.Advance(10)
            print(timer.Adjust("missing", 1))
            """;

        Assert.Equal(["true\t5", "old", "true", "new\t3", "false"], GModFixture.Output(Source));
    }

    [Fact]
    public void Failing_timer_is_reported_and_removed_without_stopping_the_others()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run("""
            timer.Create("bad", 1, 0, function() error("boom") end)
            timer.Create("good", 1, 2, function() print("good") end)
            timer.Advance(3)
            """);

        Assert.Equal(LuaExecutionStatus.Completed, result.Status);
        Assert.False(result.IsSuccess);
        Assert.Equal(["good", "good"], result.Output);
        Assert.Equal("test.lua:1: boom", Assert.Single(result.NonFatalErrors).Message);
    }

    [Fact]
    public void Endless_timers_are_bound_by_the_instruction_limit()
    {
        using var fixture = new GModFixture(limits: new LuaExecutionLimits { MaxInstructions = 10_000 });

        var result = fixture.Run("timer.Create('t', 0, 0, function() end) timer.Advance(1e9)");

        Assert.Equal(LuaExecutionStatus.LimitExceeded, result.Status);
        Assert.False(fixture.Environment.Timers.IsAdvancing);
        fixture.Runtime.Reset();
        Assert.Equal(0, fixture.Environment.Timers.Count);
    }

    [Theory]
    [InlineData("timer.Advance(-1)")]
    [InlineData("timer.Advance(0/0)")]
    [InlineData("timer.Simple(0/0, print)")]
    [InlineData("timer.Create('t', 1, 1)")]
    public void Invalid_arguments_raise_lua_errors(string source)
    {
        using var fixture = new GModFixture();

        Assert.Contains("bad argument", fixture.Run(source).Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Advancing_from_a_callback_is_an_error()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run("timer.Simple(1, function() timer.Advance(1) end) timer.Advance(1)");

        Assert.Contains("timer callback", Assert.Single(result.NonFatalErrors).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Infinite_delay_is_accepted()
    {
        Assert.Equal(["true"], GModFixture.Output(
            "timer.Create('t', math.huge, 1, print) timer.Advance(1000) print(timer.Exists('t'))"));
    }

    [Fact]
    public void Advance_is_only_available_for_simulation()
    {
        using var fixture = new GModFixture(new GModEnvironmentOptions());

        Assert.Equal(["nil"], fixture.Run("print(timer.Advance)").Output);
    }

    [Fact]
    public void Host_can_advance_timers_after_the_script()
    {
        using var fixture = new GModFixture();
        fixture.Run("timer.Simple(1, function() print('later') end)");

        Assert.Equal(["later"], fixture.Advance(1).Output);
    }

    [Fact]
    public void Unloading_a_script_removes_only_its_timers()
    {
        using var fixture = new GModFixture();
        var addon = fixture.Runtime.LoadScript(
            "addon.lua",
            "timer.Create('addon', 1, 0, print) timer.Simple(1, function() timer.Simple(1, print) end)");
        addon.Execute();
        fixture.Run("timer.Create('other', 10, 0, print) timer.Advance(1.5)");

        addon.Unload();

        Assert.Equal(1, fixture.Environment.Timers.Count);
        Assert.True(fixture.Environment.Timers.TryGet("other", out _));
    }

    [Fact]
    public void Frame_time_is_the_tick_interval()
    {
        Assert.Equal(["0.015"], GModFixture.Output("print(FrameTime())"));
    }
}
