namespace Portal.Runtime.Abstractions;

/// <summary>The outcome of one execution.</summary>
public sealed record LuaExecutionResult
{
    /// <summary>How the execution ended.</summary>
    public required LuaExecutionStatus Status { get; init; }

    /// <summary>The captured output, one entry per line.</summary>
    public IReadOnlyList<string> Output { get; init; } = [];

    /// <summary>The error that stopped the execution, if any.</summary>
    public LuaError? Error { get; init; }

    /// <summary>Errors that did not stop the execution, such as a failing timer callback.</summary>
    public IReadOnlyList<LuaError> NonFatalErrors { get; init; } = [];

    /// <summary>The values returned by the script.</summary>
    public IReadOnlyList<ScriptValue> ReturnValues { get; init; } = [];

    /// <summary>The wall-clock duration.</summary>
    public TimeSpan Duration { get; init; }

    /// <summary>Instructions charged to the execution, rounded down to the sampling interval.</summary>
    public long InstructionsCharged { get; init; }

    /// <summary>Whether the execution completed without any error, fatal or not.</summary>
    public bool IsSuccess => Status == LuaExecutionStatus.Completed && NonFatalErrors.Count == 0;

    /// <summary>Throws when an error stopped the execution.</summary>
    /// <exception cref="LuaExecutionException">The execution did not complete.</exception>
    public LuaExecutionResult ThrowIfFailed() => Error is null ? this : throw new LuaExecutionException(Error);
}
