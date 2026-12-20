namespace Portal.GMod.Files.Paths;

/// <summary>Helpers for paths with forward slashes, relative to a mount. The empty path is its root.</summary>
public static class FilePath
{
    private static readonly char[] _separators = ['/', '\\'];

    /// <summary>Simplifies a path written by a script.</summary>
    /// <param name="path">The path. Both slashes are accepted.</param>
    /// <returns>The path, or <see langword="null"/> when it contains <c>..</c>, a colon or a null character.</returns>
    public static string? Normalize(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        var names = path.Split(_separators, StringSplitOptions.RemoveEmptyEntries).Where(name => name != ".").ToList();
        return path.AsSpan().IndexOfAny(':', '\0') >= 0 || names.Contains("..") ? null : string.Join('/', names);
    }

    internal static string[] Split(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    internal static string GetName(string path) => path[(path.LastIndexOf('/') + 1)..];

    internal static string GetDirectory(string path) => path[..Math.Max(path.LastIndexOf('/'), 0)];

    /// <summary>Whether a path is below a directory.</summary>
    internal static bool IsInside(string path, string directory) =>
        path.StartsWith(directory + '/', StringComparison.OrdinalIgnoreCase);
}
