namespace Portal.GMod.Files.Mounts;

/// <summary>Turns paths written by scripts into paths of the disk that are certain to be below one directory.</summary>
public sealed class RootedDirectory
{
    private readonly string _prefix;

    /// <summary>Creates the root.</summary>
    /// <param name="directory">The directory. It does not have to exist.</param>
    public RootedDirectory(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        FullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        _prefix = Path.EndsInDirectorySeparator(FullPath) ? FullPath : FullPath + Path.DirectorySeparatorChar;
    }

    /// <summary>The absolute path of the directory.</summary>
    public string FullPath { get; }

    /// <summary>Resolves a path.</summary>
    /// <param name="relativePath">The path to resolve. The empty path is the directory itself.</param>
    /// <returns>
    /// The absolute path, or <see langword="null"/> when it leaves the directory or goes through a link.
    /// Nothing has to exist there.
    /// </returns>
    public string? Resolve(string relativePath)
    {
        ArgumentNullException.ThrowIfNull(relativePath);
        if (relativePath.Length == 0)
        {
            return FullPath;
        }

        // A colon would select a drive or an NTFS alternate data stream.
        if (relativePath.AsSpan().IndexOfAny(':', '\0') >= 0 || Path.IsPathRooted(relativePath))
        {
            return null;
        }

        var path = Path.GetFullPath(relativePath, FullPath);
        return path.StartsWith(_prefix, StringComparison.Ordinal) && !CrossesLink(path) ? path : null;
    }

    private bool CrossesLink(string path)
    {
        for (var current = path; current is not null && current.Length > _prefix.Length; current = Path.GetDirectoryName(current))
        {
            var attributes = new FileInfo(current).Attributes;

            // Windows and .NET report every flag for paths that do not exist.
            if (attributes != (FileAttributes)(-1) && attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                return true;
            }
        }

        return false;
    }
}
