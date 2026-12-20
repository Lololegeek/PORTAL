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

    /// <summary>Writes a line to the captured output.</summary>
    /// <param name="context">The environment.</param>
    /// <param name="text">The text, without a final line terminator.</param>
    public static void WriteLine(this ILuaExecutionContext context, string text)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Write(text + '\n');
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
