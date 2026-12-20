using Portal.Runtime.Sandbox;

namespace Portal.CLI.Infrastructure;

/// <summary>Lets the CLI executable act as its own sandbox worker.</summary>
internal static class SandboxWorkerHost
{
    /// <summary>The internal argument that selects the worker mode. It is not a public command.</summary>
    public const string CommandName = "__sandbox-worker";

    public static SandboxProcessOptions CreateProcessOptions()
    {
        var executable = Environment.ProcessPath
            ?? throw new InvalidOperationException("The path of the current executable is unknown.");

        // Under "dotnet portal.dll" the process is the .NET host, which needs the assembly path.
        var isDotnetHost = Path.GetFileNameWithoutExtension(executable)
            .Equals("dotnet", StringComparison.OrdinalIgnoreCase);
        string[] arguments = isDotnetHost ? [typeof(Program).Assembly.Location, CommandName] : [CommandName];
        return new SandboxProcessOptions { FileName = executable, Arguments = arguments };
    }

    public static async Task<int> RunAsync()
    {
        await using var input = Console.OpenStandardInput();
        await using var output = Console.OpenStandardOutput();
        var worker = new SandboxWorker(new CliServices().CreateInProcessExecutor());
        await worker.RunAsync(input, output, CancellationToken.None);
        return ExitCodes.Success;
    }
}
