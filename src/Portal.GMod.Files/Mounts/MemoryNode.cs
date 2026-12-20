namespace Portal.GMod.Files.Mounts;

/// <summary>A file or a directory of a <see cref="MemoryFileMount"/>.</summary>
internal sealed class MemoryNode
{
    private MemoryNode(Dictionary<string, MemoryNode>? children) => Children = children;

    /// <summary>The contents of a directory, or <see langword="null"/> for a file.</summary>
    public Dictionary<string, MemoryNode>? Children { get; }

    public byte[] Content { get; set; } = [];

    public DateTimeOffset Modified { get; set; }

    public static MemoryNode CreateFile() => new(null);

    public static MemoryNode CreateDirectory() => new(new(StringComparer.OrdinalIgnoreCase));

    public FileEntry ToEntry(string name) => new(name, Children is not null, Content.Length, Modified);
}
