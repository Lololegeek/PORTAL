using System.Collections.Frozen;
using Portal.GMod.Files.Paths;

namespace Portal.GMod.Files.Handles;

/// <summary>Opens files the way <c>file.Open</c> does.</summary>
internal sealed class FileOpener(GameFileSystem files)
{
    private static readonly FrozenSet<string> _hiddenExtensions =
        new[] { ".db", ".mdmp", ".dmp" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenSet<string> _hiddenNames =
        new[] { "server.cfg", "autoexec.cfg", "config.cfg", "listenserver.cfg", "mount.cfg" }
            .ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>Opens a file for reading.</summary>
    /// <returns>The handle, or <see langword="null"/> when the file cannot be opened.</returns>
    public FileHandle? OpenRead(string path, string searchPath)
    {
        if (_hiddenExtensions.Contains(Path.GetExtension(path)) || _hiddenNames.Contains(Path.GetFileName(path)))
        {
            return null;
        }

        return files.Read(path, searchPath) is { } content ? new ReadHandle(path, content) : null;
    }

    /// <summary>Opens a file of the data directory for writing, and creates it if needed.</summary>
    /// <param name="path">The path.</param>
    /// <param name="append">Whether to keep the current contents.</param>
    /// <returns>The handle, or <see langword="null"/> when the file cannot be opened.</returns>
    public FileHandle? OpenWrite(string path, bool append)
    {
        if (DataFileName.ForFile(path) is not { } target || !files.Data.Write(target, [], append))
        {
            return null;
        }

        return append
            ? new AppendHandle(path, target, files.Data, files.Data.Find(target)?.Size ?? 0)
            : new WriteHandle(path, target, files.Data);
    }
}
