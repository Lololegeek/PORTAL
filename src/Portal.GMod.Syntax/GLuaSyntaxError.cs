using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Syntax;

/// <summary>Creates syntax errors in the format of the Lua compiler.</summary>
internal static class GLuaSyntaxError
{
    public static LuaExecutionException Create(string scriptName, int line, string message) => new(new LuaError(
        LuaErrorKind.Syntax,
        string.Create(CultureInfo.InvariantCulture, $"{scriptName}:{line}: {message}"),
        scriptName,
        line));
}
