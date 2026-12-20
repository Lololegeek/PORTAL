using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Modules;

/// <summary>
/// Reads Lua files below one directory. Requests that leave it, directly or through a link, are refused.
/// </summary>
public sealed class DirectoryModuleResolver : ILuaModuleResolver
{
    private const long MaxFileBytes = 32L * 1024 * 1024;

    private readonly string _root;

    /// <summary>Creates a resolver.</summary>
    /// <param name="rootDirectory">The directory that contains the Lua files.</param>
    public DirectoryModuleResolver(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);
        _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(rootDirectory));
    }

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
        // A colon would select a drive or an NTFS alternate data stream.
        if (relativePath.AsSpan().IndexOfAny(':', '\0') >= 0 || Path.IsPathRooted(relativePath))
        {
            return null;
        }

        var file = new FileInfo(Path.GetFullPath(relativePath, _root));
        if (!file.FullName.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || !file.Extension.Equals(".lua", StringComparison.OrdinalIgnoreCase)
            || !file.Exists
            || file.Length > MaxFileBytes
            || CrossesLink(file))
        {
            return null;
        }

        var name = Path.GetRelativePath(_root, file.FullName).Replace('\\', '/');
        return new LuaModuleSource(name, File.ReadAllText(file.FullName));
    }

    private bool CrossesLink(FileInfo file)
    {
        for (FileSystemInfo? current = file;
             current is not null && current.FullName.Length > _root.Length;
             current = Directory.GetParent(current.FullName))
        {
            if (current.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                return true;
            }
        }

        return false;
    }
}
