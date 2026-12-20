using System.Diagnostics.CodeAnalysis;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types.MetaTables;

/// <summary>The metatables scripts can find by type name.</summary>
public sealed class MetaTableRegistry
{
    private const int FirstCustomTypeId = 256;

    private static readonly ScriptValue _nameField = ScriptValue.FromText("MetaName");
    private static readonly ScriptValue _idField = ScriptValue.FromText("MetaID");

    private readonly Dictionary<string, ILuaTable> _tables = new(StringComparer.Ordinal);
    private readonly HashSet<string> _hostTypes = new(StringComparer.Ordinal);
    private int _nextCustomTypeId = FirstCustomTypeId;

    /// <summary>Finds a metatable.</summary>
    /// <param name="name">The type name.</param>
    /// <param name="table">The metatable when the method returns <see langword="true"/>.</param>
    public bool TryGet(string name, [NotNullWhen(true)] out ILuaTable? table) => _tables.TryGetValue(name, out table);

    /// <summary>Adds a type implemented by the host, which scripts can extend but not replace.</summary>
    /// <param name="name">The type name.</param>
    /// <param name="typeId">The number returned by <c>TypeID</c>.</param>
    /// <param name="table">The metatable.</param>
    public void AddHostType(string name, int typeId, ILuaTable table)
    {
        _hostTypes.Add(name);
        Add(name, typeId, table);
    }

    /// <summary>Adds or replaces a type defined by a script.</summary>
    /// <param name="name">The type name.</param>
    /// <param name="table">The metatable.</param>
    /// <returns>Whether the type was added. Host types cannot be replaced.</returns>
    public bool TryAddScriptType(string name, ILuaTable table)
    {
        if (_hostTypes.Contains(name))
        {
            return false;
        }

        Add(name, _nextCustomTypeId++, table);
        return true;
    }

    /// <summary>Forgets every type.</summary>
    public void Clear()
    {
        _tables.Clear();
        _hostTypes.Clear();
        _nextCustomTypeId = FirstCustomTypeId;
    }

    private void Add(string name, int typeId, ILuaTable table)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(table);
        table[_nameField] = ScriptValue.FromText(name);
        table[_idField] = ScriptValue.FromNumber(typeId);
        _tables[name] = table;
    }
}
