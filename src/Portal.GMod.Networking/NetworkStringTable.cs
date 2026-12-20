using System.Diagnostics.CodeAnalysis;

namespace Portal.GMod.Networking;

/// <summary>The names shared by a server and its clients, so that messages only carry a number.</summary>
public sealed class NetworkStringTable
{
    /// <summary>The number of names the table can hold.</summary>
    public const int Capacity = 4095;

    private readonly List<string> _names = [];
    private readonly Dictionary<string, int> _ids = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds a name, unless it is there already.</summary>
    /// <param name="name">The name, as a Lua byte string.</param>
    /// <param name="id">The number of the name, starting from 1.</param>
    /// <returns>Whether the name is in the table. Otherwise, the table is full.</returns>
    public bool TryAdd(string name, out int id)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (_ids.TryGetValue(name, out id))
        {
            return true;
        }

        if (_names.Count == Capacity)
        {
            return false;
        }

        _names.Add(name);
        id = _names.Count;
        _ids.Add(name, id);
        return true;
    }

    /// <summary>Finds the number of a name.</summary>
    /// <param name="name">The name, as a Lua byte string.</param>
    /// <param name="id">The number, or 0.</param>
    public bool TryGetId(string name, out int id) => _ids.TryGetValue(name, out id);

    /// <summary>Finds a name.</summary>
    /// <param name="id">The number.</param>
    /// <param name="name">The name, or <see langword="null"/>.</param>
    public bool TryGetName(int id, [NotNullWhen(true)] out string? name)
    {
        name = id >= 1 && id <= _names.Count ? _names[id - 1] : null;
        return name is not null;
    }

    internal void Clear()
    {
        _names.Clear();
        _ids.Clear();
    }
}
