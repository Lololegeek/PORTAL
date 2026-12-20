using Microsoft.Extensions.Logging;
using Portal.CLI.Infrastructure;
using Portal.CLI.Output;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary>Runs a request for a command and shows its result.</summary>
internal static partial class ScriptExecution
{
    /// <summary>Runs a request.</summary>
    /// <returns>The exit code of the command.</returns>
    public static async Task<int> RunAsync(
        IScriptExecutor executor,
        ScriptRequest request,
        CommandContext context,
        CancellationToken cancellationToken)
    {
        LogRunning(context.Logger, request.Name, executor is SandboxProcessExecutor);
        var result = await executor.ExecuteAsync(request, cancellationToken);
        LogFinished(context.Logger, result.Status, result.Duration, result.InstructionsCharged);

        await ReportAsync(context, request.Name, result);
        return ToExitCode(result);
    }

    private static async Task ReportAsync(CommandContext context, string name, LuaExecutionResult result)
    {
        if (context.Json)
        {
            context.Output.WriteJson(ScriptResultView.Create(name, result));
            return;
        }

        foreach (var line in result.Output)
        {
            context.Output.WriteLine(line);
        }

        foreach (var error in result.NonFatalErrors.Concat(result.Error is null ? [] : [result.Error]))
        {
            await Console.Error.WriteLineAsync($"{Describe(error.Kind)}: {error.Message}");
        }
    }

    private static string Describe(LuaErrorKind kind) => kind switch
    {
        LuaErrorKind.Syntax => "syntax error",
        LuaErrorKind.UnsupportedApi => "compatibility error",
        LuaErrorKind.LimitExceeded => "limit exceeded",
        LuaErrorKind.SandboxTerminated => "sandbox terminated",
        _ => "runtime error",
    };

    private static int ToExitCode(LuaExecutionResult result) => result.Status switch
    {
        LuaExecutionStatus.LimitExceeded => ExitCodes.LimitExceeded,
        _ => result.IsSuccess ? ExitCodes.Success : ExitCodes.Failure,
    };

    [LoggerMessage(LogLevel.Information, "Running {Script} (isolated: {Isolated})")]
    private static partial void LogRunning(ILogger logger, string script, bool isolated);

    [LoggerMessage(LogLevel.Information, "Finished with status {Status} in {Duration} after {Instructions} instructions")]
    private static partial void LogFinished(
        ILogger logger,
        LuaExecutionStatus status,
        TimeSpan duration,
        long instructions);
}
