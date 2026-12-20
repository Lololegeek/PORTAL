using System.Globalization;

namespace Portal.GMod.Entities.Model;

/// <summary>An individual Steam account.</summary>
/// <param name="AccountId">The account number.</param>
public readonly record struct SteamId(uint AccountId)
{
    private const ulong FirstCommunityId = 76561197960265728;
    private const string Prefix = "STEAM_0:";

    /// <summary>The 64-bit identifier.</summary>
    public ulong CommunityId => FirstCommunityId + AccountId;

    /// <summary>Extracts the account of a 64-bit identifier. Its type and instance are ignored.</summary>
    /// <param name="communityId">The 64-bit identifier.</param>
    public static SteamId FromCommunityId(ulong communityId) => new(unchecked((uint)communityId));

    /// <summary>Reads a text such as <c>STEAM_0:1:7099</c>.</summary>
    /// <param name="text">The text.</param>
    /// <param name="steamId">The account when the method returns <see langword="true"/>.</param>
    public static bool TryParse(string text, out SteamId steamId)
    {
        ArgumentNullException.ThrowIfNull(text);
        steamId = default;
        if (text.Split(':') is not [['S', 'T', 'E', 'A', 'M', '_', _], "0" or "1", var half]
            || !uint.TryParse(half, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            || number > uint.MaxValue / 2)
        {
            return false;
        }

        steamId = new SteamId((number * 2) + (text[Prefix.Length] == '1' ? 1u : 0u));
        return true;
    }

    /// <summary>Formats the account as Garry's Mod does, such as <c>STEAM_0:1:7099</c>.</summary>
    public override string ToString() => string.Create(
        CultureInfo.InvariantCulture,
        $"{Prefix}{AccountId & 1}:{AccountId >> 1}");
}
