using System.CommandLine;
using Portal.CLI.Infrastructure;
using Portal.Core.Diagnostics;

namespace Portal.CLI.Commands;

/// <summary><c>portal doctor</c></summary>
internal static class DoctorCommand
{
    public static Command Create(CliServices services)
    {
        var command = new Command("doctor", "Check that PORTAL works on this machine.");
        command.Handle(async (_, context, cancellationToken) =>
        {
            var doctor = new InstallationDoctor(services.RuntimeFactory, CliServices.CreateSandbox());
            var checks = await doctor.RunAsync(cancellationToken);
            if (context.Json)
            {
                context.Output.WriteJson(checks);
            }
            else
            {
                context.Output.WriteTable(
                    [.. checks.Select(check => new[] { check.Passed ? "ok" : "FAILED", check.Name, check.Details })]);
            }

            return checks.All(check => check.Passed) ? ExitCodes.Success : ExitCodes.Failure;
        });
        return command;
    }
}
