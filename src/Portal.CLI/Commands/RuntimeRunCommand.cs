using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary><c>portal runtime run</c></summary>
internal static class RuntimeRunCommand
{
    public static Command Create(CliServices services)
    {
        var script = new Argument<FileInfo>("script") { Description = "The Lua file to run." };
        var includeRoot = new Option<DirectoryInfo?>("--include-root")
        {
            Description = "Directory whose Lua files scripts may read. Defaults to the directory of the script.",
        };
        var simulation = new SimulationOptions();
        var command = new Command("run", "Run a Lua script in an isolated process.") { script, includeRoot };
        simulation.AddTo(command);

        command.Handle(async (parseResult, context, cancellationToken) =>
        {
            var file = parseResult.GetValue(script)!;
            var root = parseResult.GetValue(includeRoot)?.FullName ?? file.DirectoryName!;
            var request = new ScriptRequest
            {
                Name = GetScriptName(file, root),
                Source = await ScriptSource.ReadAsync(file, cancellationToken),
                IncludeRoot = root,
            };
            return await ScriptExecution.RunAsync(
                simulation.CreateExecutor(parseResult, services),
                simulation.Apply(parseResult, request),
                context,
                cancellationToken);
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
}
