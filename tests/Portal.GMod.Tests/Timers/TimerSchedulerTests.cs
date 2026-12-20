using Portal.GMod.Timers;

namespace Portal.GMod.Tests.Timers;

public sealed class TimerSchedulerTests
{
    private readonly TimerScheduler _scheduler = new(TimeSpan.FromMilliseconds(15));
    private readonly List<string> _log = [];

    private Func<bool> Log(string text) => () =>
    {
        _log.Add($"{text}@{_scheduler.CurrentTime.TotalSeconds:0.###}");
        return true;
    };

    [Fact]
    public void Timers_run_by_due_time_then_by_scheduling_order()
    {
        _scheduler.CreateSimple(2, Log("late"));
        _scheduler.CreateSimple(1, Log("first"));
        _scheduler.Create("named", 1, 1, Log("second"));

        _scheduler.Advance(2);

        Assert.Equal(["first@1", "second@1", "late@2"], _log);
        Assert.Equal(0, _scheduler.Count);
    }

    [Fact]
    public void Repeating_timer_does_not_drift()
    {
        _scheduler.Create("t", 0.1, 0, Log("t"));

        _scheduler.Advance(0.3);

        Assert.Equal(["t@0.1", "t@0.2", "t@0.3"], _log);
    }

    [Fact]
    public void Splitting_the_advance_changes_nothing()
    {
        _scheduler.Create("t", 1, 0, Log("t"));

        for (var i = 0; i < 30; i++)
        {
            _scheduler.Advance(0.1);
        }

        Assert.Equal(["t@1", "t@2", "t@3"], _log);
    }

    [Fact]
    public void Delay_is_at_least_one_tick()
    {
        _scheduler.CreateSimple(0, Log("t"));

        _scheduler.Advance(0);
        Assert.Empty(_log);

        _scheduler.Advance(0.015);
        Assert.Equal(["t@0.015"], _log);
    }

    [Fact]
    public void Timer_created_by_a_callback_runs_in_the_same_advance()
    {
        _scheduler.CreateSimple(1, () =>
        {
            _scheduler.CreateSimple(1, Log("inner"));
            return true;
        });

        _scheduler.Advance(5);

        Assert.Equal(["inner@2"], _log);
        Assert.Equal(TimeSpan.FromSeconds(5), _scheduler.CurrentTime);
    }

    [Fact]
    public void Callback_can_replace_its_own_timer()
    {
        _scheduler.Create("t", 1, 1, () =>
        {
            _scheduler.Create("t", 1, 1, Log("replacement"));
            return true;
        });

        _scheduler.Advance(1);
        Assert.True(_scheduler.TryGet("t", out _));

        _scheduler.Advance(1);
        Assert.Equal(["replacement@2"], _log);
        Assert.False(_scheduler.TryGet("t", out _));
    }

    [Fact]
    public void Failed_callback_removes_the_timer()
    {
        _scheduler.Create("t", 1, 0, () => false);

        _scheduler.Advance(10);

        Assert.Equal(0, _scheduler.Count);
    }

    [Fact]
    public void Paused_timer_resumes_where_it_was()
    {
        var timer = _scheduler.Create("t", 10, 1, Log("t"));
        _scheduler.Advance(4);

        Assert.True(_scheduler.Pause(timer));
        Assert.False(_scheduler.Pause(timer));
        _scheduler.Advance(100);
        Assert.Equal(TimeSpan.FromSeconds(6), _scheduler.GetTimeLeft(timer));

        Assert.True(_scheduler.Resume(timer));
        _scheduler.Advance(6);
        Assert.Equal(["t@110"], _log);
    }

    [Fact]
    public void Stopped_timer_is_rewound_and_needs_a_start()
    {
        var timer = _scheduler.Create("t", 10, 1, Log("t"));
        _scheduler.Advance(4);

        Assert.True(_scheduler.Stop(timer));
        Assert.False(_scheduler.Resume(timer));
        Assert.True(_scheduler.Start(timer));
        _scheduler.Advance(10);

        Assert.Equal(["t@14"], _log);
        Assert.False(_scheduler.Start(timer));
    }

    [Fact]
    public void Clock_cannot_move_from_a_callback()
    {
        _scheduler.CreateSimple(1, () =>
        {
            Assert.Throws<InvalidOperationException>(() => _scheduler.Advance(1));
            Assert.Throws<InvalidOperationException>(_scheduler.Clear);
            return true;
        });

        _scheduler.Advance(1);
        Assert.False(_scheduler.IsAdvancing);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Invalid_advance_is_rejected(double seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _scheduler.Advance(seconds));
    }
}
