using System.Runtime.InteropServices;
using Lua;
using Lua.Standard;

namespace Portal.Runtime.Lua.Standard;

/// <summary>
/// Drops the fraction of positions and counts, as C implementations of Lua do. The engine raises an error instead.
/// </summary>
internal static class IntegerArguments
{
    private delegate ValueTask<int> EngineFunction(LuaFunctionExecutionContext context, CancellationToken token);

    public static void Install(LuaTable environment)
    {
        var strings = environment["string"].Read<LuaTable>();
        Wrap(strings, "byte", StringLibrary.Instance.Byte, 1, 2);
        Wrap(strings, "char", StringLibrary.Instance.Char, 0, int.MaxValue);
        Wrap(strings, "find", StringLibrary.Instance.Find, 2, 2);
        Wrap(strings, "gsub", StringLibrary.Instance.GSub, 3, 3);
        Wrap(strings, "match", StringLibrary.Instance.Match, 2, 2);
        Wrap(strings, "rep", StringLibrary.Instance.Rep, 1, 1);
        Wrap(strings, "sub", StringLibrary.Instance.Sub, 1, 2);

        var tables = environment["table"].Read<LuaTable>();
        Wrap(tables, "remove", TableLibrary.Instance.Remove, 1, 1);
        Wrap(tables, "unpack", TableLibrary.Instance.Unpack, 1, 2);

        // With two arguments, the second one is the value to insert.
        tables["insert"] = new LuaFunction("insert", (context, token) =>
        {
            if (context.ArgumentCount > 2)
            {
                Truncate(context, 1, 1);
            }

            return TableLibrary.Instance.Insert(context, token);
        });

        Wrap(environment["math"].Read<LuaTable>(), "random", MathematicsLibrary.Instance.Random, 0, 1);
    }

    private static void Wrap(LuaTable library, string name, EngineFunction function, int first, int last) =>
        library[name] = new LuaFunction(name, (context, token) =>
        {
            Truncate(context, first, last);
            return function(context, token);
        });

    private static void Truncate(LuaFunctionExecutionContext context, int first, int last)
    {
        // The arguments belong to the function being called, so changing them in place is safe.
        var arguments = MemoryMarshal.AsMemory(context.ArgumentsMemory).Span;
        for (var i = first; i < arguments.Length && i <= last; i++)
        {
            if (arguments[i].Type == LuaValueType.Number)
            {
                var number = arguments[i].Read<double>();
                if (double.IsFinite(number) && !double.IsInteger(number))
                {
                    arguments[i] = Math.Truncate(number);
                }
            }
        }
    }
}
