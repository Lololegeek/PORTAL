namespace Portal.GMod.Files.Mounts;

/// <summary>
/// A tree of files scripts can read. Paths come from <see cref="Paths.FilePath"/>: relative to the mount, with forward
/// slashes. The empty path is the root.
/// </summary>
public interface IFileMount
{
    /// <summary>Finds a file or a directory.</summary>
    /// <param name="path">The path.</param>
    /// <returns>The entry, or <see langword="null"/> when scripts must not see it or it does not exist.</returns>
    FileEntry? Find(string path);

    /// <summary>Lists a directory, in no particular order.</summary>
    /// <param name="directory">The path of the directory.</param>
    /// <returns>The entries. There are none when the directory does not exist.</returns>
    IEnumerable<FileEntry> List(string directory);

    /// <summary>Reads a file.</summary>
    /// <param name="path">The path.</param>
    /// <returns>The contents, or <see langword="null"/> when the file does not exist or cannot be read.</returns>
    byte[]? Read(string path);
}
