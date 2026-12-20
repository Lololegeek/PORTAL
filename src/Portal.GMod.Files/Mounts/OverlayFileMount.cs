namespace Portal.GMod.Files.Mounts;

/// <summary>Merges mounts into one tree. The first mount that has a file hides it in the others.</summary>
/// <param name="mounts">The mounts, by decreasing priority.</param>
public sealed class OverlayFileMount(IReadOnlyList<IFileMount> mounts) : IFileMount
{
    /// <inheritdoc />
    public FileEntry? Find(string path) =>
        mounts.Select(mount => mount.Find(path)).FirstOrDefault(entry => entry is not null);

    /// <inheritdoc />
    public IEnumerable<FileEntry> List(string directory) =>
        mounts.SelectMany(mount => mount.List(directory)).DistinctBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public byte[]? Read(string path) =>
        mounts.FirstOrDefault(mount => mount.Find(path) is not null)?.Read(path);
}
