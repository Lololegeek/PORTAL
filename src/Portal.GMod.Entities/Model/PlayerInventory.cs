namespace Portal.GMod.Entities.Model;

/// <summary>The weapons and the ammunition of a player.</summary>
public sealed class PlayerInventory
{
    private readonly List<GameEntity> _weapons = [];
    private GameEntity? _active;

    /// <summary>The weapons that still exist, in the order they were given.</summary>
    public IReadOnlyList<GameEntity> Weapons
    {
        get
        {
            _weapons.RemoveAll(weapon => weapon.IsRemoved);
            return _weapons;
        }
    }

    /// <summary>The weapon in the hands of the player, if any.</summary>
    public GameEntity? ActiveWeapon
    {
        get => _active is { IsRemoved: false } ? _active : null;
        set => _active = value;
    }

    /// <summary>The ammunition by type. Types are names in lower case, or numbers as text.</summary>
    public Dictionary<string, int> Ammo { get; } = new(StringComparer.Ordinal);

    /// <summary>Finds a weapon by class.</summary>
    /// <param name="className">The class.</param>
    public GameEntity? Find(string className) =>
        Weapons.FirstOrDefault(weapon => weapon.ClassName.Equals(className, StringComparison.OrdinalIgnoreCase));

    internal void Add(GameEntity weapon) => _weapons.Add(weapon);
}
