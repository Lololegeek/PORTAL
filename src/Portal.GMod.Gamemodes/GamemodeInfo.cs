namespace Portal.GMod.Gamemodes;

/// <summary>A gamemode installed on the server, as its description file presents it.</summary>
/// <param name="Name">The name of its directory.</param>
/// <param name="Title">The name shown to players.</param>
/// <param name="Maps">The patterns of the names of its maps, separated by <c>|</c>, or an empty string.</param>
/// <param name="HasMenuSystem">Whether the menu offers it.</param>
/// <param name="WorkshopId">Its Workshop item, or an empty string.</param>
public sealed record GamemodeInfo(string Name, string Title, string Maps, bool HasMenuSystem, string WorkshopId);
