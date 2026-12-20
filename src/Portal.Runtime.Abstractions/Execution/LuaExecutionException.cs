namespace Portal.Runtime.Abstractions;

/// <summary>An error raised by Lua code, or raised by the host to be seen by Lua code.</summary>
public sealed class LuaExecutionException : Exception
{
    /// <summary>Creates an exception from an error.</summary>
    /// <param name="error">The error.</param>
    /// <param name="innerException">The cause, if any.</param>
    public LuaExecutionException(LuaError error, Exception? innerException = null)
        : base(error?.Message, innerException)
    {
        ArgumentNullException.ThrowIfNull(error);
        Error = error;
    }

    /// <summary>Creates an exception without a source position.</summary>
    /// <param name="kind">The category of the error.</param>
    /// <param name="message">The message.</param>
    public LuaExecutionException(LuaErrorKind kind, string message)
        : this(new LuaError(kind, message))
    {
    }

    /// <summary>The error.</summary>
    public LuaError Error { get; }
}
