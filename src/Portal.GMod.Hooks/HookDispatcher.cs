using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>Calls hooks with the semantics of Garry's Mod's <c>hook.Call</c>.</summary>
internal sealed class HookDispatcher(HookRegistry registry, ILuaExecutionContext context)
{
    private const int MaxReturnValues = 6;

    /// <summary>
    /// Calls the hooks of an event in order. The first one to return a non-nil value ends the dispatch;
    /// otherwise the gamemode function of the same name runs.
    /// </summary>
    public ScriptValue[] Dispatch(string eventName, ScriptValue gamemode, ScriptValue[] arguments)
    {
        foreach (var snapshot in registry.GetHooks(eventName))
        {
            // An earlier callback may have removed or replaced this hook.
            if (!registry.TryGet(eventName, snapshot.Identifier, out var hook))
            {
                continue;
            }

            if (!TryBuildArguments(hook, arguments, out var callArguments))
            {
                registry.Remove(eventName, hook.Identifier);
                continue;
            }

            var results = context.RunAs(hook.Owner, () => hook.Callback.Invoke(callArguments));
            if (results.Length > 0 && !results[0].IsNil)
            {
                return results.Length > MaxReturnValues ? results[..MaxReturnValues] : results;
            }
        }

        return CallGamemode(eventName, gamemode, arguments);
    }

    /// <summary>Object identifiers are passed as the first argument, and must still be valid.</summary>
    private bool TryBuildArguments(HookRegistration hook, ScriptValue[] arguments, out ScriptValue[] callArguments)
    {
        callArguments = arguments;
        if (hook.Identifier.Kind == ScriptValueKind.String)
        {
            return true;
        }

        callArguments = [hook.Identifier, .. arguments];
        return ObjectValidity.IsValid(context, hook.Identifier);
    }

    private ScriptValue[] CallGamemode(string eventName, ScriptValue gamemode, ScriptValue[] arguments)
    {
        if (!gamemode.IsTruthy)
        {
            return [];
        }

        var function = context.Index(gamemode, LuaText.Decode(eventName));
        if (function.IsNil)
        {
            return [];
        }

        return function.TryGetFunction(out var callback)
            ? callback.Invoke([gamemode, .. arguments])
            : throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                $"gamemode field '{LuaText.Decode(eventName)}' is a {function.TypeName} value, not a function");
    }
}
