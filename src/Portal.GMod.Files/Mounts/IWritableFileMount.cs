namespace Portal.GMod.Files.Mounts;

/// <summary>
/// A tree of files scripts can change. The methods return whether the change was made. They refuse it when the
/// parent directory does not exist or when the mount is full.
/// </summary>
public interface IWritableFileMount : IFileMount
{
    /// <summary>Creates or changes a file.</summary>
    /// <param name="path">The path.</param>
    /// <param name="content">The bytes to write.</param>
    /// <param name="append">Whether to keep the current contents and write after them.</param>
    bool Write(string path, ReadOnlySpan<byte> content, bool append);

    /// <summary>Creates a directory and those above it. An existing directory counts as a success.</summary>
    /// <param name="path">The path.</param>
    bool CreateDirectory(string path);

    /// <summary>Deletes a file or an empty directory.</summary>
    /// <param name="path">The path.</param>
    bool Delete(string path);

    /// <summary>Moves a file or a directory. The target must not exist.</summary>
    /// <param name="source">The current path.</param>
    /// <param name="target">The new path.</param>
    bool Rename(string source, string target);
}
