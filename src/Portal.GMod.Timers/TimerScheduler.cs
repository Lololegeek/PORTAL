using System.Diagnostics.CodeAnalysis;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Timers;

/// <summary>
/// Runs timers against a virtual clock. Time only moves when <see cref="Advance"/> is called, and timers
/// due at the same time run in the order they were scheduled, so every run is reproducible.
/// </summary>
public sealed class TimerScheduler
{
    private static readonly TimeSpan _maxDelay = TimeSpan.FromDays(36_500);

    private readonly Dictionary<string, TimerEntry> _named = new(StringComparer.Ordinal);
    private readonly HashSet<TimerEntry> _simple = [];
    private readonly PriorityQueue<(TimerEntry Timer, long Ticket), (TimeSpan DueTime, long Ticket)> _queue = new();
    private long _lastTicket;

    /// <summary>Creates a scheduler.</summary>
    /// <param name="tickInterval">The shortest delay a timer can have.</param>
    /// <exception cref="ArgumentOutOfRangeException">The interval is zero or negative.</exception>
    public TimerScheduler(TimeSpan tickInterval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tickInterval, TimeSpan.Zero);
        TickInterval = tickInterval;
    }

    /// <summary>The shortest delay a timer can have.</summary>
    public TimeSpan TickInterval { get; }

    /// <summary>The virtual time since the scheduler was created or cleared.</summary>
    public TimeSpan CurrentTime { get; private set; }

    /// <summary>Whether <see cref="Advance"/> is in progress.</summary>
    public bool IsAdvancing { get; private set; }

    /// <summary>The number of timers that still exist.</summary>
    public int Count => _named.Count + _simple.Count;

    /// <summary>Creates a timer, replacing the one with the same name.</summary>
    /// <param name="name">The identifier.</param>
    /// <param name="delay">The delay in seconds, raised to the tick interval if shorter.</param>
    /// <param name="repetitions">The number of executions. Zero or less repeats forever.</param>
    /// <param name="callback">The function to run. Returning <see langword="false"/> removes the timer.</param>
    /// <param name="owner">The script creating the timer, if any.</param>
    public TimerEntry Create(string name, double delay, int repetitions, Func<bool> callback, ILuaScript? owner = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(callback);

        var timer = new TimerEntry(name, ToDelay(delay), repetitions, callback, owner);
        Remove(name);
        _named.Add(name, timer);
        Schedule(timer, timer.Delay);
        return timer;
    }

    /// <summary>Creates an anonymous timer that runs once.</summary>
    /// <param name="delay">The delay in seconds, raised to the tick interval if shorter.</param>
    /// <param name="callback">The function to run.</param>
    /// <param name="owner">The script creating the timer, if any.</param>
    public TimerEntry CreateSimple(double delay, Func<bool> callback, ILuaScript? owner = null)
    {
        ArgumentNullException.ThrowIfNull(callback);

        var timer = new TimerEntry(null, ToDelay(delay), 1, callback, owner);
        _simple.Add(timer);
        Schedule(timer, timer.Delay);
        return timer;
    }

    /// <summary>Finds a named timer.</summary>
    /// <param name="name">The identifier.</param>
    /// <param name="timer">The timer, or <see langword="null"/>.</param>
    public bool TryGet(string name, [NotNullWhen(true)] out TimerEntry? timer) => _named.TryGetValue(name, out timer);

    /// <summary>Removes a named timer.</summary>
    /// <param name="name">The identifier.</param>
    /// <returns>Whether the timer existed.</returns>
    public bool Remove(string name)
    {
        if (!_named.TryGetValue(name, out var timer))
        {
            return false;
        }

        Discard(timer);
        return true;
    }

    /// <summary>Removes every timer created by a script.</summary>
    /// <param name="owner">The script.</param>
    public void RemoveOwnedBy(ILuaScript owner)
    {
        foreach (var timer in _named.Values.Concat(_simple).Where(t => ReferenceEquals(t.Owner, owner)).ToArray())
        {
            Discard(timer);
        }
    }

    /// <summary>Removes every timer and rewinds the clock.</summary>
    /// <exception cref="InvalidOperationException">The scheduler is advancing.</exception>
    public void Clear()
    {
        ThrowIfAdvancing();
        _named.Clear();
        _simple.Clear();
        _queue.Clear();
        _lastTicket = 0;
        CurrentTime = TimeSpan.Zero;
    }

    /// <summary>Freezes a running timer.</summary>
    /// <param name="timer">The timer.</param>
    /// <returns>Whether the timer was running.</returns>
    public bool Pause(TimerEntry timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        return Freeze(timer, TimerState.Paused, timer.DueTime - CurrentTime);
    }

    /// <summary>Rewinds and halts a timer.</summary>
    /// <param name="timer">The timer.</param>
    /// <returns>Whether the timer was running or paused.</returns>
    public bool Stop(TimerEntry timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        return Freeze(timer, TimerState.Stopped, timer.Delay);
    }

    /// <summary>Resumes a paused timer.</summary>
    /// <param name="timer">The timer.</param>
    /// <returns>Whether the timer was paused.</returns>
    public bool Resume(TimerEntry timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        if (timer.State != TimerState.Paused)
        {
            return false;
        }

        Schedule(timer, timer.FrozenTimeLeft);
        return true;
    }

    /// <summary>Restarts the countdown of a timer, whatever its state.</summary>
    /// <param name="timer">The timer.</param>
    /// <returns>Whether the timer still exists.</returns>
    public bool Start(TimerEntry timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        if (timer.State == TimerState.Removed)
        {
            return false;
        }

        Schedule(timer, timer.Delay);
        return true;
    }

    /// <summary>Changes a timer and restarts its countdown. A paused or stopped timer stays so.</summary>
    /// <param name="timer">The timer.</param>
    /// <param name="delay">The new delay in seconds.</param>
    /// <param name="repetitions">The new number of executions, or <see langword="null"/> to keep it.</param>
    /// <param name="callback">The new function, or <see langword="null"/> to keep it.</param>
    public void Adjust(TimerEntry timer, double delay, int? repetitions = null, Func<bool>? callback = null)
    {
        ArgumentNullException.ThrowIfNull(timer);
        timer.Delay = ToDelay(delay);
        timer.Callback = callback ?? timer.Callback;
        if (repetitions is { } count)
        {
            timer.SetRepetitions(count);
        }

        if (timer.State == TimerState.Running)
        {
            Schedule(timer, timer.Delay);
        }
        else
        {
            timer.FrozenTimeLeft = timer.Delay;
        }
    }

    /// <summary>Gets the time before the next execution of a timer.</summary>
    /// <param name="timer">The timer.</param>
    public TimeSpan GetTimeLeft(TimerEntry timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        return timer.State == TimerState.Running ? timer.DueTime - CurrentTime : timer.FrozenTimeLeft;
    }

    /// <summary>Moves the clock forward and runs every timer that becomes due, in order.</summary>
    /// <param name="seconds">The time to add, in seconds.</param>
    /// <exception cref="ArgumentOutOfRangeException">The time is negative, infinite or not a number.</exception>
    /// <exception cref="InvalidOperationException">A timer callback tried to advance the clock.</exception>
    public void Advance(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0 || seconds > _maxDelay.TotalSeconds)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "The time to advance is out of range.");
        }

        ThrowIfAdvancing();
        var target = CurrentTime + TimeSpan.FromSeconds(seconds);
        IsAdvancing = true;
        try
        {
            while (TryDequeueDue(target, out var timer))
            {
                CurrentTime = timer.DueTime;
                Run(timer);
            }

            CurrentTime = target;
        }
        finally
        {
            IsAdvancing = false;
        }
    }

    private bool TryDequeueDue(TimeSpan target, [NotNullWhen(true)] out TimerEntry? timer)
    {
        while (_queue.TryPeek(out var next, out var priority) && priority.DueTime <= target)
        {
            _queue.Dequeue();
            if (next.Timer.State == TimerState.Running && next.Timer.Ticket == next.Ticket)
            {
                timer = next.Timer;
                return true;
            }
        }

        timer = null;
        return false;
    }

    private void Run(TimerEntry timer)
    {
        var ticket = timer.Ticket;
        if (!timer.IsInfinite)
        {
            timer.RepetitionsLeft--;
        }

        var succeeded = timer.Callback();
        var isFinished = !timer.IsInfinite && timer.RepetitionsLeft == 0;
        if (!succeeded || isFinished)
        {
            Discard(timer);
        }
        else if (timer.State == TimerState.Running && timer.Ticket == ticket)
        {
            // The callback did not reschedule the timer itself.
            Schedule(timer, timer.Delay);
        }
    }

    private void Schedule(TimerEntry timer, TimeSpan delay)
    {
        timer.State = TimerState.Running;
        timer.DueTime = CurrentTime + delay;
        timer.Ticket = ++_lastTicket;
        _queue.Enqueue((timer, timer.Ticket), (timer.DueTime, timer.Ticket));
    }

    private static bool Freeze(TimerEntry timer, TimerState state, TimeSpan timeLeft)
    {
        var canFreeze = timer.State == TimerState.Running
            || (timer.State == TimerState.Paused && state == TimerState.Stopped);
        if (canFreeze)
        {
            timer.State = state;
            timer.FrozenTimeLeft = timeLeft;
        }

        return canFreeze;
    }

    private void Discard(TimerEntry timer)
    {
        timer.State = TimerState.Removed;
        _simple.Remove(timer);

        // The callback may have created another timer under the same name.
        if (timer.Name is { } name && _named.TryGetValue(name, out var current) && ReferenceEquals(current, timer))
        {
            _named.Remove(name);
        }
    }

    private TimeSpan ToDelay(double seconds)
    {
        if (double.IsNaN(seconds))
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "A delay must be a number.");
        }

        return TimeSpan.FromSeconds(Math.Clamp(seconds, TickInterval.TotalSeconds, _maxDelay.TotalSeconds));
    }

    private void ThrowIfAdvancing()
    {
        if (IsAdvancing)
        {
            throw new InvalidOperationException("The clock cannot be changed from a timer callback.");
        }
    }
}
