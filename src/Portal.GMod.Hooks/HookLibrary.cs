using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>Provides the <c>hook</c> library.</summary>
public sealed class HookLibrary : ILuaLibrary
{
    /// <summary>The registered hooks.</summary>
    public HookRegistry Registry { get; } = new();

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Registry.Clear();

        var dispatcher = new HookDispatcher(Registry, context);
        context.Register("hook.Add", arguments => ReportBadArguments(context, () => Add(context, arguments)));
        context.Register("hook.Remove", arguments => ReportBadArguments(context, () => Remove(context, arguments)));
        context.Register("hook.GetTable", _ => [BuildTable(context)]);
        context.Register("hook.Call", arguments =>
            dispatcher.Dispatch(GetEventName(arguments), arguments[1], arguments.From(2)));
        context.Register("hook.Run", arguments =>
            dispatcher.Dispatch(GetEventName(arguments), context.GetGlobal("GAMEMODE"), arguments.From(1)));
    }

    /// <inheritdoc />
    public void OnScriptUnloaded(ILuaScript script) => Registry.RemoveOwnedBy(script);

    private void Add(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var eventName = GetEventName(arguments);
        var callback = arguments.GetFunction(2);
        var identifier = GetIdentifier(context, arguments);
        Registry.Add(new HookRegistration(eventName, identifier, callback, context.CurrentScript));
    }

    private void Remove(ILuaExecutionContext context, HostCallArguments arguments) =>
        Registry.Remove(GetEventName(arguments), GetIdentifier(context, arguments));

    /// <summary>Garry's Mod reports bad arguments to these functions without stopping the caller.</summary>
    private static ScriptValue[] ReportBadArguments(ILuaExecutionContext context, Action action)
    {
        try
        {
            action();
        }
        catch (LuaExecutionException exception)
        {
            context.ReportError(exception.Error);
        }

        return [];
    }

    private static string GetEventName(HostCallArguments arguments) =>
        arguments[0].TryGetByteString(out var name) ? name : throw arguments.BadArgument(0, "string");

    private static ScriptValue GetIdentifier(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var identifier = arguments[1];
        var isUsable = identifier.Kind switch
        {
            ScriptValueKind.String => true,
            ScriptValueKind.Table or ScriptValueKind.UserData or ScriptValueKind.Opaque => context.Index(identifier, "IsValid").IsTruthy,
            _ => false,
        };
        return isUsable ? identifier : throw arguments.BadArgument(1, "string");
    }

    private ScriptValue BuildTable(ILuaExecutionContext context)
    {
        var table = context.CreateTable();
        foreach (var eventName in Registry.EventNames)
        {
            var hooks = context.CreateTable();
            foreach (var hook in Registry.GetHooks(eventName))
            {
                hooks[hook.Identifier] = ScriptValue.FromFunction(hook.Callback);
            }

            table[ScriptValue.FromByteString(eventName)] = ScriptValue.FromTable(hooks);
        }

        return ScriptValue.FromTable(table);
    }
}
