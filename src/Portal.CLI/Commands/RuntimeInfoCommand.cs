using System.CommandLine;
using System.Globalization;
using Portal.CLI.Infrastructure;
using Portal.Runtime.Abstractions;

namespace Portal.CLI.Commands;

/// <summary><c>portal runtime info</c></summary>
internal static class RuntimeInfoCommand
{
    public static Command Create(CliServices services)
    {
        var command = new Command("info", "Show the Lua engine and the default limits.");
        command.Handle((_, context, _) =>
        {
            var engine = services.RuntimeFactory.Engine;
            var limits = LuaExecutionLimits.Default;
            if (context.Json)
            {
                context.Output.WriteJson(new { Engine = engine, Limits = limits });
            }
            else
            {
                context.Output.WriteTable(
                [
                    ["Engine", $"{engine.Name} {engine.Version}"],
                    ["Language", $"{engine.Language} (GLua syntax extensions are not supported yet)"],
                    ["Max instructions", Format(limits.MaxInstructions)],
                    ["Max duration", $"{Format(limits.MaxDuration.TotalSeconds)} s"],
                    ["Max allocations", $"{Format(limits.MaxAllocatedBytes)} bytes"],
                    ["Max output", $"{Format(limits.MaxOutputCharacters)} characters"],
                ]);
            }

            return Task.FromResult(ExitCodes.Success);
        });
        return command;
    }

    private static string Format(double value) => value.ToString("N0", CultureInfo.InvariantCulture);
}
