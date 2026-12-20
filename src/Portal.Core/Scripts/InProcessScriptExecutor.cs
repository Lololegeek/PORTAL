using Portal.Core.Simulation;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Scripts;

/// <summary>
/// Runs scripts with the Garry's Mod compatibility layer in the current process. It has no hard guarantees:
/// use <see cref="SandboxProcessExecutor"/> for untrusted scripts.
/// </summary>
/// <param name="runtimeFactory">Creates the runtime of each script.</param>
public sealed class InProcessScriptExecutor(ILuaRuntimeFactory runtimeFactory) : IScriptExecutor
{
    /// <inheritdoc />
    public Task<LuaExecutionResult> ExecuteAsync(ScriptRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        using var simulation = new GameSimulation(runtimeFactory, request);
        return Task.FromResult(simulation.Run());
    }
}
