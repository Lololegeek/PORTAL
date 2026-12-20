using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Modules;

/// <summary>
/// Reads Lua files below one directory. Requests that leave it, directly or through a link, are refused.
/// </summary>
/// <param name="rootDirectory">The directory that contains the Lua files.</param>
public sealed class DirectoryModuleResolver(string rootDirectory) : ILuaModuleResolver
{
    private const long MaxFileBytes = 32L * 1024 * 1024;

    private readonly RootedDirectory _root = new(rootDirectory);

    /// <inheritdoc />
    public LuaModuleSource? Resolve(string requestedPath, string? requestingModule)
    {
        ArgumentNullException.ThrowIfNull(requestedPath);

        // Garry's Mod looks next to the requesting file first, then from the root.
        var requesterDirectory = Path.GetDirectoryName(requestingModule);
        var sibling = string.IsNullOrEmpty(requesterDirectory)
            ? null
            : TryRead(Path.Join(requesterDirectory, requestedPath));
        return sibling ?? TryRead(requestedPath);
    }

    private LuaModuleSource? TryRead(string relativePath)
    {
        if (_root.Resolve(relativePath) is not { } path)
        {
            return null;
        }

        var file = new FileInfo(path);
        if (!file.Extension.Equals(".lua", StringComparison.OrdinalIgnoreCase)
            || !file.Exists
            || file.Length > MaxFileBytes)
        {
            return null;
        }

        var name = Path.GetRelativePath(_root.FullPath, path).Replace('\\', '/');
        return new LuaModuleSource(name, File.ReadAllText(path));
    }
}
