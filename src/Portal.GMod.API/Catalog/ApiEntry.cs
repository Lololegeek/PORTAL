using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Catalog;

/// <summary>The compatibility status of one Garry's Mod function.</summary>
/// <param name="Name">The global or <c>library.function</c> name.</param>
/// <param name="Status">The implementation status.</param>
/// <param name="RequiresEngine">Whether the function needs a game engine behind it.</param>
/// <param name="Notes">Known differences from Garry's Mod.</param>
/// <param name="Realm">The only side that has the function, when the catalog says so.</param>
public sealed record ApiEntry(
    string Name,
    ApiStatus Status,
    bool RequiresEngine = false,
    string? Notes = null,
    ScriptRealm? Realm = null)
{
    /// <summary>Whether scripts can use the function.</summary>
    public bool IsAvailable => Status is not (ApiStatus.NotStarted or ApiStatus.InDevelopment);

    /// <summary>Whether scripts of a side can have the function.</summary>
    /// <param name="realm">The side.</param>
    public bool ExistsOn(ScriptRealm realm) => Realm is null || Realm == realm;
}
