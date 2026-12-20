namespace Portal.Runtime.Abstractions;

/// <summary>Helpers for registering host functions.</summary>
public static class LuaExecutionContextExtensions
{
    /// <summary>
    /// Registers a function under a global name such as <c>CurTime</c> or a library name such as <c>timer.Create</c>.
    /// </summary>
    /// <param name="context">The environment.</param>
    /// <param name="qualifiedName">A name with at most one dot.</param>
    /// <param name="function">The implementation.</param>
    public static void Register(this ILuaExecutionContext context, string qualifiedName, HostFunction function)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(qualifiedName);

        var separator = qualifiedName.IndexOf('.', StringComparison.Ordinal);
        var member = qualifiedName[(separator + 1)..];
        var value = ScriptValue.FromFunction(context.CreateFunction(member, function));
        if (separator < 0)
        {
            context.SetGlobal(member, value);
        }
        else
        {
            GetOrCreateLibrary(context, qualifiedName[..separator])[ScriptValue.FromText(member)] = value;
        }
    }

    private static ILuaTable GetOrCreateLibrary(ILuaExecutionContext context, string name)
    {
        if (context.GetGlobal(name).TryGetTable(out var existing))
        {
            return existing;
        }

        var created = context.CreateTable();
        context.SetGlobal(name, ScriptValue.FromTable(created));
        return created;
    }
}
