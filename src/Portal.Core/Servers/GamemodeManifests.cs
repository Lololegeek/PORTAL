using Portal.GMod.Gamemodes;

namespace Portal.Core.Servers;

/// <summary>
/// Reads the description file (<c>gamemodes/name/name.txt</c>) of each gamemode of a server. Like Garry's Mod, a
/// gamemode without a readable file is not listed.
/// </summary>
public static class GamemodeManifests
{
    private const int MaxFileBytes = 64 * 1024;

    /// <summary>Reads the gamemodes of a server, in the order of their names.</summary>
    /// <param name="path">The <c>garrysmod</c> directory.</param>
    public static IReadOnlyList<GamemodeInfo> Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var directory = new DirectoryInfo(Path.Combine(path, "gamemodes"));
        if (!directory.Exists)
        {
            return [];
        }

        return
        [
            .. directory.GetDirectories()
                .OrderBy(gamemode => gamemode.Name, StringComparer.OrdinalIgnoreCase)
                .Select(gamemode => TryRead(gamemode))
                .OfType<GamemodeInfo>(),
        ];
    }

    private static GamemodeInfo? TryRead(DirectoryInfo gamemode)
    {
        var file = new FileInfo(Path.Combine(gamemode.FullName, gamemode.Name + ".txt"));
        if (!file.Exists || file.Length > MaxFileBytes)
        {
            return null;
        }

        try
        {
            var (_, values) = KeyValuesParser.ParseRoot(File.ReadAllText(file.FullName));
            var name = gamemode.Name.ToLowerInvariant();
            return new GamemodeInfo(
                name,
                values.GetValueOrDefault("title") ?? name,
                values.GetValueOrDefault("maps") ?? string.Empty,
                values.GetValueOrDefault("menusystem") is "1",
                values.GetValueOrDefault("workshopid") ?? string.Empty);
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException)
        {
            return null;
        }
    }
}
