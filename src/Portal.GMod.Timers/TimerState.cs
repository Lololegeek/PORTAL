namespace Portal.GMod.Timers;

/// <summary>The state of a timer.</summary>
public enum TimerState
{
    /// <summary>The timer is counting down.</summary>
    Running,

    /// <summary>The countdown is frozen and can resume where it was.</summary>
    Paused,

    /// <summary>The countdown was rewound and must be started again.</summary>
    Stopped,

    /// <summary>The timer finished, or was removed or replaced.</summary>
    Removed,
}
