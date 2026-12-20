using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.CLI.Output;
using Portal.Core.Testing;

namespace Portal.CLI.Commands;

/// <summary><c>portal runtime test</c></summary>
internal static class RuntimeTestCommand
{
    public static Command Create()
    {
        var directory = new Argument<DirectoryInfo>("directory") { Description = "The directory to search." };
        var realm = RealmOption.Create();
        var limits = new LimitOptions();
        var command = new Command("test", "Run every Lua file of a directory as a test.") { directory, realm };
        limits.AddTo(command);

        command.Handle(async (parseResult, context, cancellationToken) =>
        {
            var root = parseResult.GetValue(directory)!;
            if (!root.Exists)
            {
                throw new CliException($"directory '{root.FullName}' does not exist");
            }

            var runner = new ScriptTestRunner(limits.CreateSandbox(parseResult));
            var outcomes = await runner.RunAsync(
                root.FullName,
                parseResult.GetValue(realm),
                limits.GetLimits(parseResult),
                cancellationToken);
            if (outcomes.Count == 0)
            {
                throw new CliException($"directory '{root.FullName}' contains no Lua file");
            }

            Report(context, outcomes);
            return outcomes.All(outcome => outcome.Passed) ? ExitCodes.Success : ExitCodes.Failure;
        });
        return command;
    }

    private static void Report(CommandContext context, IReadOnlyList<ScriptTestOutcome> outcomes)
    {
        if (context.Json)
        {
            context.Output.WriteJson(outcomes.Select(outcome => new
            {
                outcome.Passed,
                outcome.Failure,
                Result = ScriptResultView.Create(outcome.Script, outcome.Result),
            }));
            return;
        }

        foreach (var outcome in outcomes)
        {
            context.Output.WriteLine(outcome.Passed
                ? $"pass  {outcome.Script}"
                : $"FAIL  {outcome.Script}: {outcome.Failure}");
        }

        context.Output.WriteLine();
        context.Output.WriteLine($"{outcomes.Count(outcome => outcome.Passed)} of {outcomes.Count} passed");
    }
}
