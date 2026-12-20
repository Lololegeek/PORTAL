using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>Provides the functions that write to the console or report errors without stopping.</summary>
/// <param name="realm">The side scripts run on. Only a server has <c>ServerLog</c>.</param>
public sealed class ConsoleLibrary(ScriptRealm realm) : ILuaLibrary
{
    private static readonly ScriptValue _metaName = ScriptValue.FromText("Color");

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.GetGlobal("tostring").TryGetFunction(out var toString);
        string Join(IEnumerable<ScriptValue> values) =>
            string.Concat(values.Select(value => toString!.Invoke(value)[0].ToString()));

        context.Register("Msg", arguments => Write(context, Join(arguments.From(0))));
        context.Register("MsgN", arguments => Write(context, Join(arguments.From(0)) + '\n'));
        context.Register("MsgC", arguments =>
            Write(context, Join(arguments.From(0).Where(value => !IsColor(context, value)))));

        if (realm == ScriptRealm.Server)
        {
            context.Register("ServerLog", arguments => Write(context, "ServerLog: " + Join(arguments.From(0).Take(1))));
        }

        foreach (var name in (string[])["Error", "ErrorNoHalt", "ErrorNoHaltWithStack"])
        {
            context.Register(name, arguments => ReportError(context, Join(arguments.From(0))));
        }
    }

    private static ScriptValue[] Write(ILuaExecutionContext context, string text)
    {
        context.Write(text);
        return [];
    }

    private static ScriptValue[] ReportError(ILuaExecutionContext context, string message)
    {
        context.ReportError(new LuaError(LuaErrorKind.Runtime, message.TrimEnd('\n')));
        return [];
    }

    private static bool IsColor(ILuaExecutionContext context, ScriptValue value) =>
        value.TryGetTable(out _) && context.Index(value, "MetaName") == _metaName;
}
