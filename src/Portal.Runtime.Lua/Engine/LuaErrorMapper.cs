using System.Globalization;
using System.Text.RegularExpressions;
using Lua;
using Lua.Runtime;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Engine;

/// <summary>Translates errors between the engine and the engine-neutral representation.</summary>
internal static partial class LuaErrorMapper
{
    private const string EnginePrefix = "Lua-CSharp: ";
    private const string KindKey = "Portal.ErrorKind";
    private const string ScriptKey = "Portal.ErrorScript";

    // The error object already contains its position, so the engine must not add another one.
    private const int NoPosition = 0;

    public static bool IsSyntaxError(Exception exception) => exception is LuaParseException or LuaCompileException;

    public static LuaError MapSyntaxError(Exception exception, string scriptName)
    {
        int? line = exception switch
        {
            LuaCompileException compile => compile.Position.Line,
            LuaParseException parse => parse.Position.Line,
            _ => null,
        };
        return new LuaError(LuaErrorKind.Syntax, LuaText.Decode(exception.Message), scriptName, line);
    }

    /// <summary>Describes an error raised while a function ran.</summary>
    /// <param name="exception">What the engine threw.</param>
    /// <param name="function">The function that the host called, if any.</param>
    public static LuaError MapRuntimeError(Exception exception, LuaFunction? function)
    {
        if (IsOutOfMemory(exception))
        {
            return new LuaError(LuaErrorKind.LimitExceeded, "out of memory");
        }

        var message = LuaText.Decode(exception.Message);
        if (message.StartsWith(EnginePrefix, StringComparison.Ordinal))
        {
            message = message[EnginePrefix.Length..];
        }

        var kind = exception.Data[KindKey] as LuaErrorKind? ?? LuaErrorKind.Runtime;
        var position = SourcePosition().Match(message);
        return position.Success
            ? new LuaError(
                kind,
                message,
                position.Groups["script"].Value,
                int.Parse(position.Groups["line"].ValueSpan, CultureInfo.InvariantCulture))
            : WithFile(new LuaError(kind, message, exception.Data[ScriptKey] as string), exception, function);
    }

    /// <summary>Turns a host error into a Lua error that scripts can catch.</summary>
    public static LuaRuntimeException ToEngineException(LuaState state, LuaExecutionException exception)
    {
        var error = WithPosition(state, exception.Error);

        // An error object raised by a callback must reach an outer pcall unchanged.
        var errorObject = exception.InnerException is LuaRuntimeException { InnerException: null } original
            && original.ErrorObject.Type != LuaValueType.String
                ? original.ErrorObject
                : LuaText.Encode(error.Message);

        var engineException = new LuaRuntimeException(state, errorObject, NoPosition);
        engineException.Data[KindKey] = error.Kind;
        engineException.Data[ScriptKey] = error.ScriptName;
        return engineException;
    }

    /// <summary>
    /// Adds the file of the function to the errors that the engine raises without a position, such as a nil table index.
    /// Otherwise they would receive the position of the caller, in another file.
    /// </summary>
    private static LuaError WithFile(LuaError error, Exception exception, LuaFunction? function)
    {
        if (exception is not LuaRuntimeException { InnerException: ArgumentException } || function is not LuaClosure closure)
        {
            return error;
        }

        var script = GetScriptName(closure);
        return error with { Message = $"{script}: {error.Message}", ScriptName = script };
    }

    private static string GetScriptName(LuaClosure closure) => LuaText.Decode(closure.Proto.ChunkName).TrimStart('@');

    /// <summary>Adds the position of the Lua code currently running, unless the error already has one.</summary>
    public static LuaError WithPosition(LuaState state, LuaError error)
    {
        if (error.ScriptName is not null)
        {
            return error;
        }

        var traceback = state.GetTraceback();
        foreach (var frame in traceback.StackFrames.ToArray().Reverse())
        {
            if (frame.Function is LuaClosure closure)
            {
                var script = GetScriptName(closure);
                var line = traceback.LastLine;
                return error with
                {
                    Message = string.Create(CultureInfo.InvariantCulture, $"{script}:{line}: {error.Message}"),
                    ScriptName = script,
                    Line = line,
                };
            }
        }

        return error;
    }

    private static bool IsOutOfMemory(Exception? exception)
    {
        while (exception is not null and not OutOfMemoryException)
        {
            exception = exception.InnerException;
        }

        return exception is not null;
    }

    [GeneratedRegex(@"^(?<script>[^\n]+?):(?<line>\d{1,9}): ", RegexOptions.CultureInvariant)]
    private static partial Regex SourcePosition();
}
