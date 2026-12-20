using System.Text;
using Lua;
using Lua.Standard;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Standard;

/// <summary>
/// Replaces the functions that write numbers with more digits than Lua does. The <c>..</c> operator has the same
/// problem, but it is part of the engine and cannot be replaced.
/// </summary>
internal static class NumberText
{
    public static void Install(LuaTable environment, ILuaExecutionContext context)
    {
        environment["tostring"] = new LuaFunction("tostring", (call, token) =>
            call.ArgumentCount > 0 && call.Arguments[0].Type == LuaValueType.Number
                ? new(call.Return(LuaNumber.Format(call.Arguments[0].Read<double>())))
                : BasicLibrary.Instance.ToString(call, token));

        context.Register("table.concat", arguments => Concatenate(context, arguments));
        context.GetGlobal("tostring").TryGetFunction(out var toString);
        context.Register("string.format", new StringFormatter(toString!).Format);
    }

    private static ScriptValue[] Concatenate(ILuaExecutionContext context, HostCallArguments arguments)
    {
        if (!arguments[0].TryGetTable(out var table))
        {
            throw arguments.BadArgument(0, "table");
        }

        var separator = arguments[1].IsNil ? string.Empty : arguments.GetString(1);
        var first = Math.Truncate(arguments.GetOptionalNumber(2) ?? 1);
        var last = Math.Truncate(arguments.GetOptionalNumber(3) ?? table.Length);
        var output = new StringBuilder();
        for (var i = first; i <= last; i++)
        {
            context.Charge(1);
            var value = table[ScriptValue.FromNumber(i)];
            if (value.TryGetNumber(out var number))
            {
                output.Append(LuaNumber.Format(number));
            }
            else if (value.TryGetByteString(out var text))
            {
                output.Append(text);
            }
            else
            {
                throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    $"invalid value ({value.TypeName}) at index {LuaNumber.Format(i)} in table for 'concat'");
            }

            if (i < last)
            {
                output.Append(separator);
            }
        }

        return [ScriptValue.FromByteString(output.ToString())];
    }
}
