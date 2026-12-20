using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Sandbox;

/// <summary>The part of an execution result that crosses the process boundary.</summary>
internal sealed record SandboxResponse(
    LuaExecutionStatus Status,
    IReadOnlyList<string> Output,
    LuaError? Error,
    IReadOnlyList<LuaError> NonFatalErrors,
    TimeSpan Duration,
    long InstructionsCharged)
{
    public static SandboxResponse FromResult(LuaExecutionResult result) => new(
        result.Status,
        result.Output,
        result.Error,
        result.NonFatalErrors,
        result.Duration,
        result.InstructionsCharged);

    public LuaExecutionResult ToResult() => new()
    {
        Status = Status,
        Output = Output,
        Error = Error,
        NonFatalErrors = NonFatalErrors,
        Duration = Duration,
        InstructionsCharged = InstructionsCharged,
    };
}
