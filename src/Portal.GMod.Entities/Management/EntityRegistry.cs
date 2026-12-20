using Portal.GMod.Entities.Model;

namespace Portal.GMod.Entities.Management;

/// <summary>Gives entities their index. Index 0 is the map, and the next ones are reserved for players.</summary>
internal sealed class EntityRegistry(int maxPlayers)
{
    /// <summary>The number of entities the engine can share with clients.</summary>
    private const int Capacity = 8176;

    private readonly GameEntity?[] _slots = new GameEntity?[Capacity];

    /// <summary>No entity has this index or a higher one.</summary>
    private int _end;

    public int Count { get; private set; }

    public GameEntity? Find(int index) => index >= 0 && index < _end ? _slots[index] : null;

    /// <summary>Lists the entities by index. Changes made during the enumeration may or may not be seen.</summary>
    public IEnumerable<GameEntity> Enumerate()
    {
        for (var i = 0; i < _end; i++)
        {
            if (_slots[i] is { } entity)
            {
                yield return entity;
            }
        }
    }

    public IEnumerable<GamePlayer> EnumeratePlayers() => Enumerate()
        .TakeWhile(entity => entity.Index <= maxPlayers)
        .OfType<GamePlayer>();

    /// <summary>Finds the first free index, or <see langword="null"/> if there is none.</summary>
    public int? FindFreeIndex(bool isPlayer)
    {
        var start = isPlayer ? 1 : maxPlayers + 1;
        var length = isPlayer ? maxPlayers : Capacity - start;
        var index = Array.IndexOf(_slots, null, start, length);
        return index < 0 ? null : index;
    }

    public void Add(GameEntity entity)
    {
        _slots[entity.Index] = entity;
        _end = Math.Max(_end, entity.Index + 1);
        Count++;
    }

    public void Remove(GameEntity entity)
    {
        _slots[entity.Index] = null;
        Count--;
        while (_end > 0 && _slots[_end - 1] is null)
        {
            _end--;
        }
    }

    public void Clear()
    {
        Array.Clear(_slots);
        _end = 0;
        Count = 0;
    }
}
