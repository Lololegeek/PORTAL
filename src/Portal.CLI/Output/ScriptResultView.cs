using Portal.Runtime.Abstractions;

namespace Portal.CLI.Output;

/// <summary>The JSON form of an execution result.</summary>
internal sealed record ScriptResultView(
    string Script,
    bool Success,
    LuaExecutionStatus Status,
    IReadOnlyList<string> Output,
    LuaError? Error,
    IReadOnlyList<LuaError> NonFatalErrors,
    double DurationMs,
    long InstructionsCharged)
{
    public static ScriptResultView Create(string script, LuaExecutionResult result) => new(
        script,
        result.IsSuccess,
        result.Status,
        result.Output,
        result.Error,
        result.NonFatalErrors,
        Math.Round(result.Duration.TotalMilliseconds, 3),
        result.InstructionsCharged);
}
