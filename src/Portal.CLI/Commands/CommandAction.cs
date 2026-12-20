using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Portal.CLI.Infrastructure;
using Portal.CLI.Output;

namespace Portal.CLI.Commands;

/// <summary>Gives every command the same logging, error handling and exit codes.</summary>
internal static partial class CommandAction
{
    public static void Handle(
        this Command command,
        Func<ParseResult, CommandContext, CancellationToken, Task<int>> handler) =>
        command.SetAction((parseResult, cancellationToken) => RunAsync(parseResult, handler, cancellationToken));

    private static async Task<int> RunAsync(
        ParseResult parseResult,
        Func<ParseResult, CommandContext, CancellationToken, Task<int>> handler,
        CancellationToken cancellationToken)
    {
        using var loggerFactory = CreateLoggerFactory(parseResult.GetValue(CommandContext.VerboseOption));
        var logger = loggerFactory.CreateLogger("portal");
        var context = new CommandContext(
            new ResultWriter(Console.Out),
            logger,
            parseResult.GetValue(CommandContext.JsonOption));
        try
        {
            return await handler(parseResult, context, cancellationToken);
        }
        catch (CliException exception)
        {
            await Console.Error.WriteLineAsync($"error: {exception.Message}");
            return ExitCodes.InvalidUsage;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogUnexpectedError(logger, exception);
            return ExitCodes.InternalError;
        }
    }

    private static ILoggerFactory CreateLoggerFactory(bool verbose) => LoggerFactory.Create(builder => builder
        .SetMinimumLevel(verbose ? LogLevel.Debug : LogLevel.Warning)
        .AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.ColorBehavior = LoggerColorBehavior.Disabled;
        })
        .Services.Configure<ConsoleLoggerOptions>(options => options.LogToStandardErrorThreshold = LogLevel.Trace));

    [LoggerMessage(LogLevel.Error, "PORTAL failed unexpectedly. Please report this error.")]
    private static partial void LogUnexpectedError(ILogger logger, Exception exception);
}
