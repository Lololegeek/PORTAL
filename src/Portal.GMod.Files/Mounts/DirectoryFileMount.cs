using Portal.GMod.Files.Paths;

namespace Portal.GMod.Files.Mounts;

/// <summary>Shows a directory of the disk without allowing changes. Links are hidden.</summary>
public sealed class DirectoryFileMount : IFileMount
{
    private readonly RootedDirectory _root;
    private readonly string? _extension;

    /// <summary>Creates a mount.</summary>
    /// <param name="directory">The directory to show.</param>
    /// <param name="extension">
    /// The only extension scripts can see, such as <c>.lua</c>, or <see langword="null"/> for every file.
    /// </param>
    public DirectoryFileMount(string directory, string? extension = null)
    {
        _root = new RootedDirectory(directory);
        _extension = extension;
    }

    /// <inheritdoc />
    public FileEntry? Find(string path)
    {
        if (_root.Resolve(path) is not { } fullPath)
        {
            return null;
        }

        FileSystemInfo info = Directory.Exists(fullPath) ? new DirectoryInfo(fullPath) : new FileInfo(fullPath);
        return info.Exists && IsVisible(info) ? ToEntry(info, FilePath.GetName(path)) : null;
    }

    /// <inheritdoc />
    public IEnumerable<FileEntry> List(string directory)
    {
        if (_root.Resolve(directory) is not { } fullPath || !Directory.Exists(fullPath))
        {
            return [];
        }

        try
        {
            return
            [
                .. new DirectoryInfo(fullPath).EnumerateFileSystemInfos()
                    .Where(info => !info.Attributes.HasFlag(FileAttributes.ReparsePoint) && IsVisible(info))
                    .Select(info => ToEntry(info, info.Name)),
            ];
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Scripts see a directory they cannot list as empty.
            return [];
        }
    }

    /// <inheritdoc />
    public byte[]? Read(string path)
    {
        if (Find(path) is not { IsDirectory: false })
        {
            return null;
        }

        try
        {
            return File.ReadAllBytes(_root.Resolve(path)!);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The contract of Read: null when the file cannot be read.
            return null;
        }
    }

    private bool IsVisible(FileSystemInfo info) =>
        info is DirectoryInfo
        || _extension is null
        || info.Extension.Equals(_extension, StringComparison.OrdinalIgnoreCase);

    private static FileEntry ToEntry(FileSystemInfo info, string name) => new(
        name,
        info is DirectoryInfo,
        info is FileInfo file ? file.Length : 0,
        new DateTimeOffset(info.LastWriteTimeUtc));
}
