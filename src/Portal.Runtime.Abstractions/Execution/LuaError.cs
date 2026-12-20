namespace Portal.Runtime.Abstractions;

/// <summary>Describes an error raised by a script or by its sandbox.</summary>
/// <param name="Kind">The category of the error.</param>
/// <param name="Message">The message, including its source position when Lua provides one.</param>
/// <param name="ScriptName">The file or chunk in which the error occurred, when known.</param>
/// <param name="Line">The one-based line, when known.</param>
public sealed record LuaError(LuaErrorKind Kind, string Message, string? ScriptName = null, int? Line = null);
