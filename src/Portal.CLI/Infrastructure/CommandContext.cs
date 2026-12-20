using System.CommandLine;
using Microsoft.Extensions.Logging;
using Portal.CLI.Output;

namespace Portal.CLI.Infrastructure;

/// <summary>What a command needs to report its results.</summary>
/// <param name="Output">Writes results to the standard output.</param>
/// <param name="Logger">Writes logs to the standard error.</param>
/// <param name="Json">Whether results must be written as JSON.</param>
internal sealed record CommandContext(ResultWriter Output, ILogger Logger, bool Json)
{
    public static readonly Option<bool> VerboseOption = new("--verbose", "-v")
    {
        Description = "Write detailed logs to the standard error.",
        Recursive = true,
    };

    public static readonly Option<bool> JsonOption = new("--json")
    {
        Description = "Write the result as JSON.",
        Recursive = true,
    };
}
