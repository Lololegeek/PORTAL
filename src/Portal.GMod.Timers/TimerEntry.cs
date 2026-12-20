using Portal.Runtime.Abstractions;

namespace Portal.GMod.Timers;

/// <summary>A scheduled callback. Only <see cref="TimerScheduler"/> changes it.</summary>
public sealed class TimerEntry
{
    internal TimerEntry(string? name, TimeSpan delay, int repetitions, Func<bool> callback, ILuaScript? owner)
    {
        Name = name;
        Delay = delay;
        Owner = owner;
        Callback = callback;
        SetRepetitions(repetitions);
    }

    /// <summary>The identifier, or <see langword="null"/> for a simple timer.</summary>
    public string? Name { get; }

    /// <summary>The time between two executions.</summary>
    public TimeSpan Delay { get; internal set; }

    /// <summary>The executions left. Zero for a timer that repeats forever.</summary>
    public int RepetitionsLeft { get; internal set; }

    /// <summary>Whether the timer repeats forever.</summary>
    public bool IsInfinite { get; private set; }

    /// <summary>The current state.</summary>
    public TimerState State { get; internal set; }

    /// <summary>The script that created the timer, if any.</summary>
    public ILuaScript? Owner { get; }

    /// <summary>The time of the next execution, when running.</summary>
    internal TimeSpan DueTime { get; set; }

    /// <summary>The time left on the countdown, when paused or stopped.</summary>
    internal TimeSpan FrozenTimeLeft { get; set; }

    /// <summary>Identifies the latest scheduling, so stale queue entries can be skipped.</summary>
    internal long Ticket { get; set; }

    /// <summary>Runs the timer. Returns <see langword="false"/> when the callback failed.</summary>
    internal Func<bool> Callback { get; set; }

    internal void SetRepetitions(int repetitions)
    {
        IsInfinite = repetitions <= 0;
        RepetitionsLeft = Math.Max(0, repetitions);
    }
}
