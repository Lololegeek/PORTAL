using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>Implements Garry's Mod's <c>IsValid</c> convention.</summary>
public static class ObjectValidity
{
    /// <summary>Calls the object's <c>IsValid</c> method. Objects without one are invalid.</summary>
    /// <param name="context">The environment.</param>
    /// <param name="value">The object.</param>
    /// <exception cref="LuaExecutionException">The value cannot be indexed, or the method failed.</exception>
    public static bool IsValid(ILuaExecutionContext context, ScriptValue value)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!value.IsTruthy || !context.Index(value, "IsValid").TryGetFunction(out var method))
        {
            return false;
        }

        var results = method.Invoke(value);
        return results.Length > 0 && results[0].IsTruthy;
    }
}
