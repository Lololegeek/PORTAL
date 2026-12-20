namespace Portal.GMod.Entities.Model;

/// <summary>Who a player is.</summary>
/// <param name="Name">The displayed name.</param>
/// <param name="SteamId">The Steam account.</param>
public sealed record PlayerProfile(string Name, SteamId SteamId)
{
    /// <summary>The address and port of the player.</summary>
    public string Address { get; init; } = "127.0.0.1:27005";

    /// <summary>Whether the server controls the player.</summary>
    public bool IsBot { get; init; }
}
