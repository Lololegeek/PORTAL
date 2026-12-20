using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.GMod.API.Catalog;

namespace Portal.CLI.Commands;

/// <summary><c>portal compatibility inspect</c></summary>
internal static class CompatibilityInspectCommand
{
    public static Command Create()
    {
        var api = new Argument<string>("api") { Description = "The function name, such as timer.Create." };
        var command = new Command("inspect", "Show the status of one Garry's Mod function.") { api };
        command.Handle((parseResult, context, _) =>
        {
            var name = parseResult.GetValue(api)!;
            if (!ApiCatalog.Default.TryGet(name, out var entry))
            {
                throw new CliException($"'{name}' is not in the catalog (names are case-sensitive)");
            }

            if (context.Json)
            {
                context.Output.WriteJson(entry);
            }
            else
            {
                context.Output.WriteTable(
                [
                    ["Name", entry.Name],
                    ["Status", entry.Status.ToString()],
                    ["Needs an engine adapter", entry.RequiresEngine ? "yes" : "no"],
                    ["Notes", entry.Notes ?? "-"],
                ]);
            }

            return Task.FromResult(ExitCodes.Success);
        });
        return command;
    }
}
