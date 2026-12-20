using System.Runtime.InteropServices;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Diagnostics;

/// <summary>Checks that PORTAL works on this machine, by running real scripts.</summary>
/// <param name="runtimeFactory">The factory to check.</param>
/// <param name="sandbox">The isolated executor to check.</param>
public sealed class InstallationDoctor(ILuaRuntimeFactory runtimeFactory, IScriptExecutor sandbox)
{
    private const string ProbeOutput = "ready";

    private static readonly ScriptRequest _probe = new() { Name = "doctor.lua", Source = $"print('{ProbeOutput}')" };

    /// <summary>Runs every check.</summary>
    /// <param name="cancellationToken">Cancels the checks.</param>
    public async Task<IReadOnlyList<DiagnosticCheck>> RunAsync(CancellationToken cancellationToken)
    {
        var engine = runtimeFactory.Engine;
        return
        [
            new DiagnosticCheck(
                ".NET runtime",
                true,
                $"{RuntimeInformation.FrameworkDescription} on {RuntimeInformation.RuntimeIdentifier}"),
            await ProbeAsync(
                "Lua engine",
                $"{engine.Name} {engine.Version} ({engine.Language})",
                new Scripts.InProcessScriptExecutor(runtimeFactory),
                cancellationToken),
            await ProbeAsync("Sandbox process", "isolated execution works", sandbox, cancellationToken),
        ];
    }

    private static async Task<DiagnosticCheck> ProbeAsync(
        string name,
        string details,
        IScriptExecutor executor,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await executor.ExecuteAsync(_probe, cancellationToken);
            return result.IsSuccess && result.Output is [ProbeOutput]
                ? new DiagnosticCheck(name, true, details)
                : new DiagnosticCheck(name, false, result.Error?.Message ?? "the probe script printed the wrong output");
        }
        catch (InvalidOperationException exception)
        {
            return new DiagnosticCheck(name, false, exception.Message);
        }
    }
}
