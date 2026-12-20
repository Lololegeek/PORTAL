using System.Runtime.CompilerServices;
using Lua;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Engine;

/// <summary>A table handle that compares by the identity of the Lua table.</summary>
internal sealed class LuaTableReference(LuaTable table, LuaValueConverter values) : ILuaTable
{
    public LuaTable Table { get; } = table;

    public int Length => Table.ArrayLength;

    public IEnumerable<KeyValuePair<ScriptValue, ScriptValue>> Entries
    {
        get
        {
            foreach (var (key, value) in Table)
            {
                if (value.Type != LuaValueType.Nil)
                {
                    yield return new(values.ToScript(key), values.ToScript(value));
                }
            }
        }
    }

    public ScriptValue this[ScriptValue key]
    {
        get => values.ToScript(Table[LuaValueConverter.ToEngine(key)]);
        set => Table[LuaValueConverter.ToEngine(key)] = LuaValueConverter.ToEngine(value);
    }

    public override bool Equals(object? obj) => obj is LuaTableReference other && ReferenceEquals(Table, other.Table);

    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Table);
}
