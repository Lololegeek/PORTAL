namespace Portal.GMod.API.Catalog;

/// <summary>The compatibility status of one Garry's Mod function.</summary>
/// <param name="Name">The global or <c>library.function</c> name.</param>
/// <param name="Status">The implementation status.</param>
/// <param name="RequiresEngine">Whether the function needs a game engine behind it.</param>
/// <param name="Notes">Known differences from Garry's Mod.</param>
public sealed record ApiEntry(string Name, ApiStatus Status, bool RequiresEngine = false, string? Notes = null)
{
    /// <summary>Whether scripts can use the function.</summary>
    public bool IsAvailable => Status is not (ApiStatus.NotStarted or ApiStatus.InDevelopment);
}
