using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Commands;

/// <summary><c>portal runtime server</c></summary>
internal static class RuntimeServerCommand
{
    public static Command Create(CliServices services)
    {
        var directory = new Argument<DirectoryInfo>("directory")
        {
            Description = "The garrysmod directory, with its lua, gamemodes and addons directories.",
        };
        var gamemode = new Option<string>("--gamemode")
        {
            Description = "Name of the gamemode, which is its directory in gamemodes.",
            DefaultValueFactory = _ => "sandbox",
        };
        var script = new Option<FileInfo?>("--script") { Description = "Lua file to run once the server has started." };
        gamemode.Validators.Add(result =>
        {
            var name = result.GetValueOrDefault<string>();
            if (string.IsNullOrWhiteSpace(name) || name.AsSpan().IndexOfAny("/\\.:") >= 0)
            {
                result.AddError("Option '--gamemode' must be the name of a directory.");
            }
        });
        var simulation = new SimulationOptions();
        var command = new Command("server", "Start a Garry's Mod server in an isolated process and report what fails.")
        {
            directory, gamemode, script,
        };
        simulation.AddTo(command);

        command.Handle(async (parseResult, context, cancellationToken) =>
        {
            var root = parseResult.GetValue(directory)!;
            if (!root.Exists)
            {
                throw new CliException($"directory not found: {root.FullName}");
            }

            var file = parseResult.GetValue(script);
            var name = parseResult.GetValue(gamemode)!;
            var request = new ScriptRequest
            {
                Name = file?.Name ?? name,
                Source = file is null ? string.Empty : await ScriptSource.ReadAsync(file, cancellationToken),
                Server = new ServerRequest(root.FullName, name),
            };
            return await ScriptExecution.RunAsync(
                simulation.CreateExecutor(parseResult, services),
                simulation.Apply(parseResult, request),
                context,
                cancellationToken);
        });
        return command;
    }
}
