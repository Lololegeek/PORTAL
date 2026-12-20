using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Json;

/// <summary>Converts table keys to and from the names of JSON objects, which are always strings.</summary>
internal static class JsonKey
{
    /// <summary>Returns the name of a key, or <see langword="null"/> when its type cannot be a name.</summary>
    public static string? Format(ScriptValue key)
    {
        if (key.TryGetByteString(out var text))
        {
            return text;
        }

        if (key.TryGetNumber(out var number))
        {
            return double.IsInfinity(number) ? (number > 0 ? "Infinity" : "-Infinity") : LuaNumber.Format(number);
        }

        return key.Kind == ScriptValueKind.Boolean ? (key.IsTruthy ? "true" : "false") : null;
    }

    /// <summary>Guesses the key a name was written from. Names that look like numbers or booleans are converted.</summary>
    /// <param name="name">The name.</param>
    /// <exception cref="LuaExecutionException">The name means NaN, which cannot be a key.</exception>
    public static ScriptValue Parse(string name)
    {
        switch (name.ToLowerInvariant())
        {
            case "true":
                return ScriptValue.FromBoolean(true);
            case "false":
                return ScriptValue.FromBoolean(false);
            case "inf" or "infinity":
                return ScriptValue.FromNumber(double.PositiveInfinity);
            case "-inf" or "-infinity":
                return ScriptValue.FromNumber(double.NegativeInfinity);
            case "nan":
                throw new LuaExecutionException(LuaErrorKind.Runtime, "table index is NaN");
        }

        const NumberStyles Style =
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
        return double.TryParse(name, Style, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number)
            ? ScriptValue.FromNumber(number)
            : ScriptValue.FromByteString(name);
    }
}
