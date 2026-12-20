using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Portal.Runtime.Abstractions;

/// <summary>
/// An engine-neutral Lua value. Reference values compare by the identity of the underlying Lua object.
/// </summary>
public readonly struct ScriptValue : IEquatable<ScriptValue>
{
    private readonly double _number;
    private readonly object? _reference;

    private ScriptValue(ScriptValueKind kind, double number, object? reference)
    {
        Kind = kind;
        _number = number;
        _reference = reference;
    }

    /// <summary>The Lua <c>nil</c> value.</summary>
    public static ScriptValue Nil => default;

    /// <summary>The type of this value.</summary>
    public ScriptValueKind Kind { get; }

    /// <summary>Whether this value is <c>nil</c>.</summary>
    public bool IsNil => Kind == ScriptValueKind.Nil;

    /// <summary>Whether Lua treats this value as true in a condition.</summary>
    public bool IsTruthy => Kind switch
    {
        ScriptValueKind.Nil => false,
        ScriptValueKind.Boolean => _number != 0,
        _ => true,
    };

    /// <summary>The type name Lua's <c>type</c> function would report.</summary>
    public string TypeName => Kind switch
    {
        ScriptValueKind.Nil => "nil",
        ScriptValueKind.Boolean => "boolean",
        ScriptValueKind.Number => "number",
        ScriptValueKind.String => "string",
        ScriptValueKind.Table => "table",
        ScriptValueKind.Function => "function",
        ScriptValueKind.UserData => "userdata",
        _ => "userdata",
    };

    /// <summary>Creates a boolean value.</summary>
    /// <param name="value">The boolean.</param>
    public static ScriptValue FromBoolean(bool value) => new(ScriptValueKind.Boolean, value ? 1 : 0, null);

    /// <summary>Creates a number value.</summary>
    /// <param name="value">The number.</param>
    public static ScriptValue FromNumber(double value) => new(ScriptValueKind.Number, value, null);

    /// <summary>Creates a string value from .NET text, encoded as UTF-8.</summary>
    /// <param name="text">The text.</param>
    public static ScriptValue FromText(string text) => FromByteString(LuaText.Encode(text));

    /// <summary>Creates a string value from a Lua byte string.</summary>
    /// <param name="bytes">A string whose characters each hold one byte.</param>
    public static ScriptValue FromByteString(string bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        return new(ScriptValueKind.String, 0, bytes);
    }

    /// <summary>Creates a table value.</summary>
    /// <param name="table">The table.</param>
    public static ScriptValue FromTable(ILuaTable table)
    {
        ArgumentNullException.ThrowIfNull(table);
        return new(ScriptValueKind.Table, 0, table);
    }

    /// <summary>Creates a function value.</summary>
    /// <param name="function">The function.</param>
    public static ScriptValue FromFunction(ILuaFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return new(ScriptValueKind.Function, 0, function);
    }

    /// <summary>Creates a userdata value.</summary>
    /// <param name="userData">The userdata.</param>
    public static ScriptValue FromUserData(ILuaUserData userData)
    {
        ArgumentNullException.ThrowIfNull(userData);
        return new(ScriptValueKind.UserData, 0, userData);
    }

    /// <summary>Wraps an engine-specific reference that host code can only pass around.</summary>
    /// <param name="reference">The engine-specific object.</param>
    public static ScriptValue FromOpaque(object reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        return new(ScriptValueKind.Opaque, 0, reference);
    }

    /// <summary>Reads a number.</summary>
    /// <param name="value">The number when the method returns <see langword="true"/>.</param>
    public bool TryGetNumber(out double value)
    {
        value = _number;
        return Kind == ScriptValueKind.Number;
    }

    /// <summary>Reads a string without decoding it.</summary>
    /// <param name="bytes">The Lua byte string when the method returns <see langword="true"/>.</param>
    public bool TryGetByteString([NotNullWhen(true)] out string? bytes)
    {
        bytes = Kind == ScriptValueKind.String ? (string)_reference! : null;
        return bytes is not null;
    }

    /// <summary>Reads a function.</summary>
    /// <param name="function">The function, or <see langword="null"/>.</param>
    public bool TryGetFunction([NotNullWhen(true)] out ILuaFunction? function)
    {
        function = Kind == ScriptValueKind.Function ? (ILuaFunction)_reference! : null;
        return function is not null;
    }

    /// <summary>Reads a table.</summary>
    /// <param name="table">The table, or <see langword="null"/>.</param>
    public bool TryGetTable([NotNullWhen(true)] out ILuaTable? table)
    {
        table = Kind == ScriptValueKind.Table ? (ILuaTable)_reference! : null;
        return table is not null;
    }

    /// <summary>Reads a host object.</summary>
    /// <typeparam name="T">The expected type of the object.</typeparam>
    /// <param name="value">The object, or <see langword="null"/>.</param>
    public bool TryGetHostObject<T>([NotNullWhen(true)] out T? value)
        where T : class
    {
        value = Kind == ScriptValueKind.UserData ? ((ILuaUserData)_reference!).Value as T : null;
        return value is not null;
    }

    /// <summary>Reads a userdata.</summary>
    /// <param name="userData">The userdata, or <see langword="null"/>.</param>
    public bool TryGetUserData([NotNullWhen(true)] out ILuaUserData? userData)
    {
        userData = Kind == ScriptValueKind.UserData ? (ILuaUserData)_reference! : null;
        return userData is not null;
    }

    /// <summary>Reads an engine-specific reference.</summary>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    public bool TryGetOpaque([NotNullWhen(true)] out object? reference)
    {
        reference = Kind == ScriptValueKind.Opaque ? _reference : null;
        return reference is not null;
    }

    /// <inheritdoc />
    public bool Equals(ScriptValue other) =>
        Kind == other.Kind && _number.Equals(other._number) && Equals(_reference, other._reference);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ScriptValue other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Kind, _number, _reference);

    /// <summary>Compares two values.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    public static bool operator ==(ScriptValue left, ScriptValue right) => left.Equals(right);

    /// <summary>Compares two values.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    public static bool operator !=(ScriptValue left, ScriptValue right) => !left.Equals(right);

    /// <summary>Formats the value for diagnostics, without running Lua code.</summary>
    public override string ToString() => Kind switch
    {
        ScriptValueKind.Boolean => IsTruthy ? "true" : "false",
        ScriptValueKind.Number => LuaNumber.Format(_number),
        ScriptValueKind.String => LuaText.Decode((string)_reference!),
        _ => TypeName,
    };
}
