using System.CommandLine;
using Portal.CLI.Infrastructure;

namespace Portal.CLI.Commands;

/// <summary>Assembles the commands and runs the one requested.</summary>
internal sealed class CommandLineApplication
{
    private readonly RootCommand _root;

    public CommandLineApplication(CliServices services)
    {
        var runtime = new Command("runtime", "Run and test Lua scripts in the PORTAL runtime.")
        {
            RuntimeInfoCommand.Create(services),
            RuntimeRunCommand.Create(services),
            RuntimeServerCommand.Create(services),
            RuntimeTestCommand.Create(),
        };
        var compatibility = new Command("compatibility", "Explore the status of the Garry's Mod API.")
        {
            CompatibilityListCommand.Create(),
            CompatibilityInspectCommand.Create(),
        };

        _root = new RootCommand("PORTAL - Garry's Mod to s&box migration toolkit (early prototype).")
        {
            DoctorCommand.Create(services),
            runtime,
            compatibility,
        };
        _root.Options.Add(CommandContext.JsonOption);
        _root.Options.Add(CommandContext.VerboseOption);
    }

    public async Task<int> RunAsync(string[] args)
    {
        var parseResult = _root.Parse(args);
        var exitCode = await parseResult.InvokeAsync();
        return parseResult.Errors.Count > 0 ? ExitCodes.InvalidUsage : exitCode;
    }
}
