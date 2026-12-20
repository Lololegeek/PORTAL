namespace Portal.GMod.Files.Mounts;

/// <summary>Lets scripts change a directory of the disk. Links are hidden and cannot be written through.</summary>
public sealed class WritableDirectoryMount : IWritableFileMount
{
    /// <summary>How much scripts can add by default: 256 MB.</summary>
    public const long DefaultCapacity = 256L * 1024 * 1024;

    private readonly RootedDirectory _root;
    private readonly DirectoryFileMount _reader;
    private readonly StorageQuota _quota;

    /// <summary>Creates a mount, and its directory if needed.</summary>
    /// <param name="directory">The directory scripts can change.</param>
    /// <param name="capacity">The number of bytes scripts can add. Each entry also counts for 4096 bytes.</param>
    /// <exception cref="IOException">The directory cannot be created.</exception>
    public WritableDirectoryMount(string directory, long capacity = DefaultCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _root = new RootedDirectory(directory);
        _reader = new DirectoryFileMount(directory);
        _quota = new StorageQuota(capacity);
        Directory.CreateDirectory(_root.FullPath);
    }

    /// <inheritdoc />
    public FileEntry? Find(string path) => _reader.Find(path);

    /// <inheritdoc />
    public IEnumerable<FileEntry> List(string directory) => _reader.List(directory);

    /// <inheritdoc />
    public byte[]? Read(string path) => _reader.Read(path);

    /// <inheritdoc />
    public bool Write(string path, ReadOnlySpan<byte> content, bool append)
    {
        if (_root.Resolve(path) is not { } fullPath)
        {
            return false;
        }

        var current = Find(path);
        var growth = content.Length - (append ? 0 : current?.Size ?? 0) + (current is null ? StorageQuota.EntryCost : 0);
        if (!_quota.Allows(growth))
        {
            return false;
        }

        try
        {
            using var stream = new FileStream(fullPath, append ? FileMode.Append : FileMode.Create, FileAccess.Write);
            stream.Write(content);
        }
        catch (Exception exception) when (IsRefusal(exception))
        {
            return false;
        }

        _quota.Record(growth);
        return true;
    }

    /// <inheritdoc />
    public bool CreateDirectory(string path)
    {
        if (_root.Resolve(path) is not { } fullPath)
        {
            return false;
        }

        var missing = CountMissingDirectories(fullPath) * StorageQuota.EntryCost;
        return _quota.Allows(missing) && Try(() => Directory.CreateDirectory(fullPath), missing);
    }

    /// <inheritdoc />
    public bool Delete(string path)
    {
        if (path.Length == 0 || _root.Resolve(path) is not { } fullPath || Find(path) is not { } entry)
        {
            return false;
        }

        // Directory.Delete refuses directories that are not empty.
        return Try(
            () =>
            {
                if (entry.IsDirectory)
                {
                    Directory.Delete(fullPath);
                }
                else
                {
                    File.Delete(fullPath);
                }
            },
            -entry.Size - StorageQuota.EntryCost);
    }

    /// <inheritdoc />
    public bool Rename(string source, string target)
    {
        if (source.Length == 0
            || _root.Resolve(source) is not { } sourcePath
            || _root.Resolve(target) is not { } targetPath
            || Find(source) is null
            || Find(target) is not null)
        {
            return false;
        }

        return Try(() => Directory.Move(sourcePath, targetPath), 0);
    }

    private int CountMissingDirectories(string fullPath)
    {
        var count = 0;
        for (var current = fullPath;
             current is not null && current.Length > _root.FullPath.Length && !Directory.Exists(current);
             current = Path.GetDirectoryName(current))
        {
            count++;
        }

        return count;
    }

    /// <summary>Makes a change and records its size, unless the system refuses it.</summary>
    private bool Try(Action change, long growth)
    {
        try
        {
            change();
        }
        catch (Exception exception) when (IsRefusal(exception))
        {
            return false;
        }

        _quota.Record(growth);
        return true;
    }

    private static bool IsRefusal(Exception exception) => exception is IOException or UnauthorizedAccessException;
}
