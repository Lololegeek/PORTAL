namespace Portal.Runtime.Abstractions;

/// <summary>How an execution ended.</summary>
public enum LuaExecutionStatus
{
    /// <summary>The execution ran to its end. Non-fatal errors may still have been reported.</summary>
    Completed,

    /// <summary>An error stopped the execution.</summary>
    Failed,

    /// <summary>The sandbox stopped the execution.</summary>
    LimitExceeded,
}
