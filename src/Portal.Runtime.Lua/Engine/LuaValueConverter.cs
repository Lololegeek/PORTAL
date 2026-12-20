using Lua;
using Portal.Runtime.Abstractions;
using ILuaUserData = Lua.ILuaUserData;

namespace Portal.Runtime.Lua.Engine;

/// <summary>Converts values between the engine and the engine-neutral representation.</summary>
internal sealed class LuaValueConverter(LuaSession session)
{
    public ScriptValue ToScript(LuaValue value) => value.Type switch
    {
        LuaValueType.Nil => ScriptValue.Nil,
        LuaValueType.Boolean => ScriptValue.FromBoolean(value.Read<bool>()),
        LuaValueType.Number => ScriptValue.FromNumber(value.Read<double>()),
        LuaValueType.String => ScriptValue.FromByteString(value.Read<string>()),
        LuaValueType.Table => ScriptValue.FromTable(new LuaTableReference(value.Read<LuaTable>(), this)),
        LuaValueType.Function => ScriptValue.FromFunction(new LuaFunctionReference(value.Read<LuaFunction>(), session)),
        LuaValueType.UserData when value.Read<ILuaUserData>() is LuaUserDataReference reference =>
            ScriptValue.FromUserData(reference),
        _ => ScriptValue.FromOpaque(value),
    };

    public ScriptValue[] ToScript(ReadOnlySpan<LuaValue> values)
    {
        var converted = new ScriptValue[values.Length];
        for (var i = 0; i < values.Length; i++)
        {
            converted[i] = ToScript(values[i]);
        }

        return converted;
    }

    public static LuaValue ToEngine(ScriptValue value)
    {
        if (value.TryGetNumber(out var number))
        {
            return number;
        }

        if (value.TryGetByteString(out var text))
        {
            return text;
        }

        if (value.TryGetTable(out var table))
        {
            return table is LuaTableReference reference ? reference.Table : throw ForeignValue(nameof(value));
        }

        if (value.TryGetFunction(out var function))
        {
            return function is LuaFunctionReference reference ? reference.Function : throw ForeignValue(nameof(value));
        }

        if (value.TryGetUserData(out var userData))
        {
            return userData is LuaUserDataReference reference
                ? LuaValue.FromUserData(reference)
                : throw ForeignValue(nameof(value));
        }

        if (value.TryGetOpaque(out var opaque))
        {
            return opaque is LuaValue engineValue ? engineValue : throw ForeignValue(nameof(value));
        }

        return value.IsNil ? LuaValue.Nil : value.IsTruthy;
    }

    private static ArgumentException ForeignValue(string parameterName) =>
        new("The value was created by a different Lua engine.", parameterName);
}
