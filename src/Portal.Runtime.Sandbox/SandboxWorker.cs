namespace Portal.Runtime.Sandbox;

/// <summary>The worker side of the sandbox: reads one request, runs it, writes one response.</summary>
/// <param name="executor">Runs the script inside the worker process.</param>
public sealed class SandboxWorker(IScriptExecutor executor)
{
    /// <summary>Handles one request.</summary>
    /// <param name="input">The stream carrying the request.</param>
    /// <param name="output">The stream that receives the response.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    public async Task RunAsync(Stream input, Stream output, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(input, SandboxProtocol.Encoding);
        var request = SandboxProtocol.Deserialize<ScriptRequest>(await reader.ReadToEndAsync(cancellationToken));

        var result = await executor.ExecuteAsync(request, cancellationToken);

        await using var writer = new StreamWriter(output, SandboxProtocol.Encoding);
        await writer.WriteAsync(SandboxProtocol.Serialize(SandboxResponse.FromResult(result)));
    }
}
