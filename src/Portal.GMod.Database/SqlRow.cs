namespace Portal.GMod.Database;

/// <summary>A row of a result. Every value is text, as in Garry's Mod.</summary>
/// <param name="Columns">The names and values, in order.</param>
internal sealed record SqlRow(IReadOnlyList<(string Name, string Value)> Columns);
