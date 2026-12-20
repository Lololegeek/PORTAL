using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types.MetaTables;

/// <summary>Provides <c>FindMetaTable</c> and <c>RegisterMetaTable</c>. Install it before any type.</summary>
/// <param name="registry">The registry to expose.</param>
public sealed class MetaTableLibrary(MetaTableRegistry registry) : ILuaLibrary
{
    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        registry.Clear();
        context.Register("FindMetaTable", Find);
        context.Register("RegisterMetaTable", Register);
    }

    private ScriptValue[] Find(HostCallArguments arguments) =>
        [registry.TryGet(LuaText.Decode(arguments.GetString(0)), out var table)
            ? ScriptValue.FromTable(table)
            : ScriptValue.Nil];

    private ScriptValue[] Register(HostCallArguments arguments)
    {
        var name = LuaText.Decode(arguments.GetString(0));
        if (!arguments[1].TryGetTable(out var table))
        {
            throw arguments.BadArgument(1, "table");
        }

        return registry.TryAddScriptType(name, table)
            ? []
            : throw new LuaExecutionException(LuaErrorKind.Runtime, $"cannot override the metatable of '{name}'");
    }
}
