using Portal.GMod.Files.Mounts;

namespace Portal.Core.Servers;

/// <summary>The files of a Garry's Mod server, read from its <c>garrysmod</c> directory.</summary>
public static class ServerDirectory
{
    private const string LuaExtension = ".lua";

    private static readonly string[] _scriptDirectories = ["gamemodes", "lua"];

    /// <summary>Finds the file of a map of the server.</summary>
    /// <param name="path">The <c>garrysmod</c> directory.</param>
    /// <param name="mapName">The name of the map, without extension.</param>
    /// <returns>The path of the file, or <see langword="null"/> if the server does not have the map.</returns>
    public static string? FindMap(string path, string mapName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(mapName);
        if (mapName.IndexOfAny(['/', '\\', ':']) >= 0 || mapName.Contains("..", StringComparison.Ordinal))
        {
            return null;
        }

        var file = Path.Combine(path, "maps", mapName + ".bsp");
        return File.Exists(file) ? file : null;
    }

    /// <summary>Merges the Lua files as Garry's Mod does: addons first, then gamemodes, then <c>lua/</c>.</summary>
    /// <param name="path">The <c>garrysmod</c> directory.</param>
    public static IFileMount CreateLuaMount(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var roots = new List<string>();
        var addons = new DirectoryInfo(Path.Combine(path, "addons"));
        if (addons.Exists)
        {
            roots.AddRange(addons.GetDirectories().Select(addon => addon.FullName).Order(StringComparer.OrdinalIgnoreCase));
        }

        roots.Add(path);
        return new OverlayFileMount(
        [
            .. roots.SelectMany(_ => _scriptDirectories, Path.Combine)
                .Where(Directory.Exists)
                .Select(directory => new DirectoryFileMount(directory, LuaExtension)),
        ]);
    }
}
