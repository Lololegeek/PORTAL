using Lua;
using Lua.Standard;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua.Standard;

namespace Portal.Runtime.Lua.Sandbox;

/// <summary>
/// Opens the standard libraries and keeps only allowlisted members, so a function added by an engine
/// upgrade stays unavailable until it is reviewed.
/// </summary>
internal static class StandardLibraryInstaller
{
    private static readonly string[] _globals =
    [
        "_G", "_VERSION", "assert", "error", "getmetatable", "ipairs", "next", "pairs", "pcall", "rawequal",
        "rawget", "rawset", "select", "setmetatable", "tonumber", "tostring", "type", "xpcall",
    ];

    private static readonly Dictionary<string, string[]> _libraries = new()
    {
        ["coroutine"] = ["create", "resume", "running", "status", "wrap", "yield"],
        ["math"] =
        [
            "abs", "acos", "asin", "atan", "atan2", "ceil", "cos", "cosh", "deg", "exp", "floor", "fmod", "frexp",
            "huge", "ldexp", "log", "log10", "max", "min", "modf", "pi", "pow", "rad", "random", "randomseed",
            "sin", "sinh", "sqrt", "tan", "tanh",
        ],
        ["debug"] = ["getinfo", "traceback"],
        ["os"] = ["clock", "date", "difftime", "time"],
        ["string"] =
        [
            "byte", "char", "find", "format", "gmatch", "gsub", "len", "lower", "match", "rep", "reverse", "sub",
            "upper",
        ],
        ["table"] = ["concat", "insert", "remove", "sort"],
    };

    public static void Install(LuaState state, ILuaExecutionContext context, LuaExecutionLimits limits)
    {
        state.OpenBasicLibrary();
        state.OpenCoroutineLibrary();
        state.OpenMathLibrary();
        state.OpenOperatingSystemLibrary();
        state.OpenStringLibrary();
        state.OpenTableLibrary();
        state.OpenDebugLibrary();

        IntegerArguments.Install(state.Environment);

        // Lua 5.1 and GLua expose unpack as a global; Lua 5.2 moved it to the table library.
        var unpack = state.Environment["table"].Read<LuaTable>()["unpack"];
        Prune(state.Environment);
        state.Environment["unpack"] = unpack;
        DebugInfo.Install(state.Environment);
        LuaJitRandom.Install(state.Environment);

        NumberText.Install(state.Environment, context);
        InstallPrint(context);
        context.Register("math.log10", arguments => [ScriptValue.FromNumber(Math.Log10(arguments.GetNumber(0)))]);
        InstallBoundedRep(context, limits.MaxRepeatedStringLength);
    }

    private static void Prune(LuaTable environment)
    {
        KeepOnly(environment, [.. _globals, .. _libraries.Keys]);
        foreach (var (name, members) in _libraries)
        {
            KeepOnly(environment[name].Read<LuaTable>(), members);
        }
    }

    private static void KeepOnly(LuaTable table, string[] allowed)
    {
        var removed = table
            .Select(entry => entry.Key)
            .Where(key => !key.TryRead<string>(out var name) || !allowed.Contains(name, StringComparer.Ordinal))
            .ToArray();
        foreach (var key in removed)
        {
            table[key] = LuaValue.Nil;
        }
    }

    private static void InstallPrint(ILuaExecutionContext context)
    {
        var toString = GetFunction(context, "tostring");
        context.Register("print", arguments =>
        {
            var parts = arguments.From(0).Select(value => toString.Invoke(value)[0].ToString());
            context.WriteLine(string.Join('\t', parts));
            return [];
        });
    }

    private static void InstallBoundedRep(ILuaExecutionContext context, int maxLength)
    {
        context.GetGlobal("string").TryGetTable(out var strings);
        strings![ScriptValue.FromText("rep")].TryGetFunction(out var rep);
        context.Register("string.rep", arguments =>
        {
            var text = arguments.GetString(0);
            var count = Math.Max(0, arguments.GetNumber(1));
            var separator = arguments[2].IsNil ? string.Empty : arguments.GetString(2);
            if ((text.Length + (double)separator.Length) * count > maxLength)
            {
                throw new LuaExecutionException(LuaErrorKind.Runtime, "resulting string too large");
            }

            return rep!.Invoke(
                ScriptValue.FromByteString(text),
                ScriptValue.FromNumber(count),
                ScriptValue.FromByteString(separator));
        });
    }

    private static ILuaFunction GetFunction(ILuaExecutionContext context, string name) =>
        context.GetGlobal(name).TryGetFunction(out var function)
            ? function
            : throw new InvalidOperationException($"The engine does not provide '{name}'.");
}
