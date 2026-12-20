namespace Portal.GMod.Files.Mounts;

/// <summary>A mount without files, for hosts that have nothing to show.</summary>
public sealed class EmptyFileMount : IFileMount
{
    /// <inheritdoc />
    public FileEntry? Find(string path) => null;

    /// <inheritdoc />
    public IEnumerable<FileEntry> List(string directory) => [];

    /// <inheritdoc />
    public byte[]? Read(string path) => null;
}
