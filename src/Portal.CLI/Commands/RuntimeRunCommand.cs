using System.CommandLine;
using Microsoft.Extensions.Logging;
using Portal.CLI.Infrastructure;
using Portal.CLI.Output;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary><c>portal runtime run</c></summary>
internal static partial class RuntimeRunCommand
{
    /// <summary>The number of players the Source engine supports.</summary>
    private const int MaxPlayers = 128;

    public static Command Create(CliServices services)
    {
        var script = new Argument<FileInfo>("script") { Description = "The Lua file to run." };
        var advance = new Option<double>("--advance")
        {
            Description = "Virtual seconds to let timers run after the script.",
        };
        var includeRoot = new Option<DirectoryInfo?>("--include-root")
        {
            Description = "Directory whose Lua files scripts may read. Defaults to the directory of the script.",
        };
        var dataDirectory = new Option<DirectoryInfo?>("--data-dir")
        {
            Description = "Directory that the file library may change. By default, files stay in memory.",
        };
        var realm = RealmOption.Create();
        var players = new Option<string[]>("--player")
        {
            Description = "Name of a player who joins after the script. Repeat it for several players.",
        };
        var inProcess = new Option<bool>("--in-process")
        {
            Description = "Run without process isolation. Only for scripts you trust.",
        };
        advance.Validators.Add(result =>
        {
            if (result.GetValueOrDefault<double>() is not (>= 0 and <= 1_000_000))
            {
                result.AddError("Option '--advance' must be between 0 and 1000000.");
            }
        });

        players.Validators.Add(result =>
        {
            if (result.Tokens.Count > MaxPlayers)
            {
                result.AddError($"Option '--player' can be used {MaxPlayers} times at most.");
            }
        });

        var limits = new LimitOptions();
        var command = new Command("run", "Run a Lua script in an isolated process.")
        {
            script, realm, players, advance, includeRoot, dataDirectory, inProcess,
        };
        limits.AddTo(command);

        command.Handle(async (parseResult, context, cancellationToken) =>
        {
            var file = parseResult.GetValue(script)!;
            var root = parseResult.GetValue(includeRoot)?.FullName ?? file.DirectoryName!;
            var request = new ScriptRequest
            {
                Name = GetScriptName(file, root),
                Source = await ReadSourceAsync(file, cancellationToken),
                IncludeRoot = root,
                DataDirectory = CreateDataDirectory(parseResult.GetValue(dataDirectory)),
                Realm = parseResult.GetValue(realm),
                Players = parseResult.GetValue(players) ?? [],
                AdvanceSeconds = parseResult.GetValue(advance),
                Limits = limits.GetLimits(parseResult),
            };
            var isolated = !parseResult.GetValue(inProcess);
            LogRunning(context.Logger, file.FullName, isolated);

            var executor = isolated ? limits.CreateSandbox(parseResult) : services.CreateInProcessExecutor();
            var result = await executor.ExecuteAsync(request, cancellationToken);
            LogFinished(context.Logger, result.Status, result.Duration, result.InstructionsCharged);

            await ReportAsync(context, request.Name, result);
            return ToExitCode(result);
        });
        return command;
    }

    /// <summary>Names the script relative to the include root, so that its includes resolve next to it.</summary>
    private static string GetScriptName(FileInfo file, string root)
    {
        var relative = Path.GetRelativePath(root, file.FullName);
        var isInsideRoot = !relative.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(relative);
        return isInsideRoot ? relative.Replace('\\', '/') : file.Name;
    }

    private static string? CreateDataDirectory(DirectoryInfo? directory)
    {
        try
        {
            directory?.Create();
            return directory?.FullName;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CliException($"cannot create data directory: {exception.Message}");
        }
    }

    private static async Task<string> ReadSourceAsync(FileInfo file, CancellationToken cancellationToken)
    {
        try
        {
            return await File.ReadAllTextAsync(file.FullName, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CliException($"cannot read script: {exception.Message}");
        }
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
