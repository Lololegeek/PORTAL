using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Sandbox;

/// <summary>
/// Runs each script in its own process. Unlike the in-process limits, this survives scripts that block
/// inside one engine call, exhaust the heap or overflow the stack.
/// </summary>
/// <param name="options">The configuration of the worker process.</param>
public sealed class SandboxProcessExecutor(SandboxProcessOptions options) : IScriptExecutor
{
    /// <inheritdoc />
    public async Task<LuaExecutionResult> ExecuteAsync(ScriptRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var stopwatch = Stopwatch.StartNew();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(request.Limits.MaxDuration + options.GracePeriod);

        using var process = Start();
        try
        {
            return await ExchangeAsync(process, request, stopwatch, deadline.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Terminated(stopwatch, "the script did not stop in time and its process was killed");
        }
        finally
        {
            await KillAsync(process);
        }
    }

    private static async Task<LuaExecutionResult> ExchangeAsync(
        Process process,
        ScriptRequest request,
        Stopwatch stopwatch,
        CancellationToken cancellationToken)
    {
        // Read both streams while writing, so that neither side can block on a full pipe.
        var output = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var diagnostics = process.StandardError.ReadToEndAsync(cancellationToken);
        try
        {
            await process.StandardInput.WriteAsync(SandboxProtocol.Serialize(request).AsMemory(), cancellationToken);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // The worker died before reading the request. Its exit code explains why.
        }

        var json = await output;
        await diagnostics;
        await process.WaitForExitAsync(cancellationToken);
        if (process.ExitCode != 0)
        {
            return Terminated(stopwatch, DescribeCrash(process.ExitCode, await diagnostics));
        }

        try
        {
            return SandboxProtocol.Deserialize<SandboxResponse>(json).ToResult();
        }
        catch (JsonException exception)
        {
            return Terminated(stopwatch, $"the sandbox process sent an invalid response: {exception.Message}");
        }
    }

    private Process Start()
    {
        var startInfo = new ProcessStartInfo(options.FileName, options.Arguments)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = SandboxProtocol.Encoding,
            StandardOutputEncoding = SandboxProtocol.Encoding,
            StandardErrorEncoding = SandboxProtocol.Encoding,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        SandboxEnvironment.Apply(startInfo.Environment, options.MaxHeapBytes);

        try
        {
            return Process.Start(startInfo)
                ?? throw new InvalidOperationException("The sandbox process did not start.");
        }
        catch (Win32Exception exception)
        {
            throw new InvalidOperationException(
                $"The sandbox process '{options.FileName}' could not be started: {exception.Message}",
                exception);
        }
    }

    private static async Task KillAsync(Process process)
    {
        if (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync(CancellationToken.None);
        }
    }

    private static string DescribeCrash(int exitCode, string diagnostics)
    {
        var code = string.Create(CultureInfo.InvariantCulture, $"0x{exitCode:X8}");
        var reason = diagnostics
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .FirstOrDefault();
        return reason is null
            ? $"the sandbox process crashed with exit code {code}"
            : $"the sandbox process crashed with exit code {code}: {reason}";
    }

    private static LuaExecutionResult Terminated(Stopwatch stopwatch, string message) => new()
    {
        Status = LuaExecutionStatus.LimitExceeded,
        Error = new LuaError(LuaErrorKind.SandboxTerminated, message),
        Duration = stopwatch.Elapsed,
    };
}
