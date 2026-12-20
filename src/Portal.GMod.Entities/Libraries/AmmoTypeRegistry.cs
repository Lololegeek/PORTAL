namespace Portal.GMod.Entities.Libraries;

/// <summary>Numbers the ammo types that scripts add. The numbers are only kept, since nothing fires a weapon.</summary>
internal sealed class AmmoTypeRegistry
{
    private readonly Dictionary<string, int> _numbers = new(StringComparer.Ordinal);

    /// <summary>Returns the number of an ammo type, numbering it when it is new. Numbers start at 1.</summary>
    /// <param name="name">The name of the ammo type, as bytes.</param>
    public int Add(string name)
    {
        if (!_numbers.TryGetValue(name, out var number))
        {
            number = _numbers.Count + 1;
            _numbers.Add(name, number);
        }

        return number;
    }
}
