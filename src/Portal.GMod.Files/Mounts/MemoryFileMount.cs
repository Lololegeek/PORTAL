using Portal.GMod.Files.Paths;

namespace Portal.GMod.Files.Mounts;

/// <summary>Keeps files in memory. They disappear with the mount. Names are not case-sensitive.</summary>
public sealed class MemoryFileMount : IWritableFileMount
{
    /// <summary>How much scripts can store by default: 64 MB.</summary>
    public const long DefaultCapacity = 64L * 1024 * 1024;

    private readonly TimeProvider _time;
    private readonly StorageQuota _quota;
    private readonly MemoryNode _root = MemoryNode.CreateDirectory();

    /// <summary>Creates an empty mount.</summary>
    /// <param name="capacity">The number of bytes scripts can store. Each entry also counts for 4096 bytes.</param>
    /// <param name="time">The clock used for modification times, or <see langword="null"/> for the system clock.</param>
    public MemoryFileMount(long capacity = DefaultCapacity, TimeProvider? time = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _quota = new StorageQuota(capacity);
        _time = time ?? TimeProvider.System;
        _root.Modified = _time.GetUtcNow();
    }

    /// <inheritdoc />
    public FileEntry? Find(string path) => FindNode(path)?.ToEntry(FilePath.GetName(path));

    /// <inheritdoc />
    public IEnumerable<FileEntry> List(string directory) =>
        FindNode(directory)?.Children?.Select(child => child.Value.ToEntry(child.Key)).ToList() ?? [];

    /// <inheritdoc />
    public byte[]? Read(string path) => FindNode(path) is { Children: null } file ? file.Content : null;

    /// <inheritdoc />
    public bool Write(string path, ReadOnlySpan<byte> content, bool append)
    {
        var name = FilePath.GetName(path);
        if (FindParent(path) is not { } siblings)
        {
            return false;
        }

        var exists = siblings.TryGetValue(name, out var file);
        file ??= MemoryNode.CreateFile();
        var growth = content.Length - (append ? 0 : file.Content.Length) + (exists ? 0 : StorageQuota.EntryCost);
        if (file.Children is not null || !_quota.Allows(growth))
        {
            return false;
        }

        file.Content = append ? [.. file.Content, .. content] : content.ToArray();
        file.Modified = _time.GetUtcNow();
        siblings[name] = file;
        _quota.Record(growth);
        return true;
    }

    /// <inheritdoc />
    public bool CreateDirectory(string path)
    {
        var current = _root;
        foreach (var name in FilePath.Split(path))
        {
            if (current.Children is null)
            {
                return false;
            }

            if (!current.Children.TryGetValue(name, out var next))
            {
                if (!_quota.Allows(StorageQuota.EntryCost))
                {
                    return false;
                }

                next = MemoryNode.CreateDirectory();
                next.Modified = _time.GetUtcNow();
                current.Children.Add(name, next);
                _quota.Record(StorageQuota.EntryCost);
            }

            current = next;
        }

        return current.Children is not null;
    }

    /// <inheritdoc />
    public bool Delete(string path)
    {
        if (path.Length == 0 || FindNode(path) is not { } node || node.Children is { Count: > 0 })
        {
            return false;
        }

        _quota.Record(-node.Content.Length - StorageQuota.EntryCost);
        return FindParent(path)!.Remove(FilePath.GetName(path));
    }

    /// <inheritdoc />
    public bool Rename(string source, string target)
    {
        if (source.Length == 0
            || FindNode(source) is not { } node
            || FindNode(target) is not null
            || FilePath.IsInside(target, source)
            || FindParent(target) is not { } targetSiblings)
        {
            return false;
        }

        FindParent(source)!.Remove(FilePath.GetName(source));
        targetSiblings.Add(FilePath.GetName(target), node);
        return true;
    }

    private MemoryNode? FindNode(string path)
    {
        var current = _root;
        foreach (var name in FilePath.Split(path))
        {
            if (current.Children is null || !current.Children.TryGetValue(name, out var next))
            {
                return null;
            }

            current = next;
        }

        return current;
    }

    private Dictionary<string, MemoryNode>? FindParent(string path) => FindNode(FilePath.GetDirectory(path))?.Children;
}
