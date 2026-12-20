using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Limits;

/// <summary>
/// Stops an execution that exceeded a limit. The engine treats cancellation as uncatchable,
/// so <c>pcall</c> and <c>coroutine.resume</c> cannot swallow it.
/// </summary>
internal sealed class ExecutionLimitException(string message, Exception? innerException = null)
    : OperationCanceledException(message, innerException)
{
    public LuaError ToError() => new(LuaErrorKind.LimitExceeded, Message);
}
