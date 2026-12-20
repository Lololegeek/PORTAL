using Portal.GMod.Files.Paths;

namespace Portal.GMod.Files.Mounts;

/// <summary>Shows other mounts as the directories of one root.</summary>
/// <param name="mounts">The mounts by directory name.</param>
/// <param name="created">The modification time of the directories that hold the mounts.</param>
internal sealed class CombinedMount(IReadOnlyDictionary<string, IFileMount> mounts, DateTimeOffset created) : IFileMount
{
    public FileEntry? Find(string path)
    {
        if (path.Length == 0)
        {
            return CreateDirectory(string.Empty);
        }

        var (mount, rest) = Locate(path);
        if (mount is null)
        {
            return null;
        }

        return rest.Length == 0 ? CreateDirectory(path) : mount.Find(rest);
    }

    public IEnumerable<FileEntry> List(string directory)
    {
        if (directory.Length == 0)
        {
            return mounts.Keys.Select(CreateDirectory);
        }

        var (mount, rest) = Locate(directory);
        return mount?.List(rest) ?? [];
    }

    public byte[]? Read(string path)
    {
        var (mount, rest) = Locate(path);
        return mount?.Read(rest);
    }

    private (IFileMount? Mount, string Path) Locate(string path)
    {
        var first = FilePath.Split(path).FirstOrDefault(string.Empty);
        return mounts.TryGetValue(first, out var mount)
            ? (mount, path[first.Length..].TrimStart('/'))
            : (null, string.Empty);
    }

    private FileEntry CreateDirectory(string name) => new(name, IsDirectory: true, Size: 0, created);
}
