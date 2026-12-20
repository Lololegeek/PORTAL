using System.Globalization;

namespace Portal.Runtime.Abstractions;

/// <summary>The arguments of a host function call, with Lua-style validation.</summary>
public sealed class HostCallArguments
{
    private readonly string _functionName;
    private readonly ScriptValue[] _values;

    /// <summary>Creates the argument list of one call.</summary>
    /// <param name="functionName">The function name used in error messages.</param>
    /// <param name="values">The arguments.</param>
    public HostCallArguments(string functionName, ScriptValue[] values)
    {
        ArgumentNullException.ThrowIfNull(functionName);
        ArgumentNullException.ThrowIfNull(values);
        _functionName = functionName;
        _values = values;
    }

    /// <summary>The number of arguments passed.</summary>
    public int Count => _values.Length;

    /// <summary>Gets an argument, or <c>nil</c> when it was not passed.</summary>
    /// <param name="index">The zero-based position.</param>
    public ScriptValue this[int index] => index < _values.Length ? _values[index] : ScriptValue.Nil;

    /// <summary>Copies the arguments from a position to the end.</summary>
    /// <param name="start">The zero-based position of the first argument to copy.</param>
    public ScriptValue[] From(int start) => start >= _values.Length ? [] : _values[start..];

    /// <summary>Gets a required string. Numbers are converted, as Lua does.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The Lua byte string.</returns>
    /// <exception cref="LuaExecutionException">The argument has another type.</exception>
    public string GetString(int index)
    {
        var value = this[index];
        if (value.TryGetByteString(out var text))
        {
            return text;
        }

        return value.TryGetNumber(out var number)
            ? LuaNumber.Format(number)
            : throw BadArgument(index, "string");
    }

    /// <summary>Gets a required number. Numeric strings are converted, as Lua does.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <exception cref="LuaExecutionException">The argument is not a number.</exception>
    public double GetNumber(int index) =>
        this[index].TryGetNumber(out var number) || TryParseNumber(this[index], out number)
            ? number
            : throw BadArgument(index, "number");

    /// <summary>Gets an optional number.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The number, or <see langword="null"/> for <c>nil</c>.</returns>
    /// <exception cref="LuaExecutionException">The argument is neither <c>nil</c> nor a number.</exception>
    public double? GetOptionalNumber(int index) => this[index].IsNil ? null : GetNumber(index);

    /// <summary>Gets a required function.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <exception cref="LuaExecutionException">The argument is not a function.</exception>
    public ILuaFunction GetFunction(int index) =>
        this[index].TryGetFunction(out var function) ? function : throw BadArgument(index, "function");

    /// <summary>Gets an optional function.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The function, or <see langword="null"/> for <c>nil</c>.</returns>
    /// <exception cref="LuaExecutionException">The argument is neither <c>nil</c> nor a function.</exception>
    public ILuaFunction? GetOptionalFunction(int index) => this[index].IsNil ? null : GetFunction(index);

    /// <summary>Creates Lua's "bad argument" error.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <param name="expected">The expected type.</param>
    public LuaExecutionException BadArgument(int index, string expected)
    {
        var actual = index < _values.Length ? _values[index].TypeName : "no value";
        return new LuaExecutionException(
            LuaErrorKind.Runtime,
            $"bad argument #{index + 1} to '{_functionName}' ({expected} expected, got {actual})");
    }

    private static bool TryParseNumber(ScriptValue value, out double number)
    {
        number = 0;
        return value.TryGetByteString(out var text)
            && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
            && double.IsFinite(number);
    }
}
