using System.Text;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;

namespace Portal.GMod.Entities.Management;

/// <summary>Computes the number returned by <c>Player:UniqueID</c>, which old addons use as a storage key.</summary>
internal static class LegacyUniqueId
{
    private const uint ReversedPolynomial = 0xEDB88320;

    public static uint Compute(GamePlayer player, IWorld world) =>
        world.MaxPlayers == 1 ? 1 : ComputeCrc32($"gm_{player.Profile.SteamId}_gm");

    private static uint ComputeCrc32(string text)
    {
        var crc = uint.MaxValue;
        foreach (var value in Encoding.ASCII.GetBytes(text))
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1) == 0 ? crc >> 1 : (crc >> 1) ^ ReversedPolynomial;
            }
        }

        return ~crc;
    }
}
