namespace Portal.GMod.Entities.Model;

/// <summary>An entity as the map file describes it.</summary>
/// <param name="KeyValues">The keys and values, in order. The class is the value of <c>classname</c>.</param>
public sealed record MapEntity(IReadOnlyList<KeyValuePair<string, string>> KeyValues)
{
    /// <summary>The entity class, or an empty string.</summary>
    public string ClassName =>
        KeyValues.FirstOrDefault(pair => pair.Key.Equals("classname", StringComparison.OrdinalIgnoreCase)).Value
        ?? string.Empty;

    /// <summary>The name that other entities use, or an empty string.</summary>
    public string TargetName =>
        KeyValues.FirstOrDefault(pair => pair.Key.Equals("targetname", StringComparison.OrdinalIgnoreCase)).Value
        ?? string.Empty;
}
