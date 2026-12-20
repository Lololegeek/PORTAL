namespace Portal.GMod.Entities.Scripting;

/// <summary>When an entity thinks.</summary>
internal sealed class ThinkState
{
    /// <summary>The time chosen with <c>NextThink</c>, if any.</summary>
    public double? NextTime { get; set; }

    /// <summary>Whether the function is running.</summary>
    public bool IsRunning { get; set; }

    /// <summary>The number of the last call that was scheduled.</summary>
    public long Ticket { get; set; }
}
