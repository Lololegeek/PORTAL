using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.GMod.API.Catalog;

namespace Portal.CLI.Commands;

/// <summary><c>portal compatibility list</c></summary>
internal static class CompatibilityListCommand
{
    public static Command Create()
    {
        var status = new Option<ApiStatus?>("--status") { Description = "Only show functions with this status." };
        var command = new Command("list", "List the Garry's Mod functions PORTAL knows about.") { status };
        command.Handle((parseResult, context, _) =>
        {
            var filter = parseResult.GetValue(status);
            var entries = ApiCatalog.Default.Entries
                .Where(entry => filter is null || entry.Status == filter)
                .ToArray();
            if (context.Json)
            {
                context.Output.WriteJson(entries);
            }
            else
            {
                context.Output.WriteTable(
                    [.. entries.Select(entry => new[] { entry.Name, entry.Status.ToString(), entry.Notes ?? "" })]);
            }

            return Task.FromResult(ExitCodes.Success);
        });
        return command;
    }
}
