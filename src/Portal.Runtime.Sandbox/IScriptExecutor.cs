using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Sandbox;

/// <summary>Runs a script in a fresh runtime.</summary>
public interface IScriptExecutor
{
    /// <summary>Runs a script. Script and sandbox failures are returned, not thrown.</summary>
    /// <param name="request">The script and its configuration.</param>
    /// <param name="cancellationToken">Cancels the execution.</param>
    Task<LuaExecutionResult> ExecuteAsync(ScriptRequest request, CancellationToken cancellationToken);
}
