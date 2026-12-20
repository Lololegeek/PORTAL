using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Modules;

/// <summary>Finds the files requested by <c>include</c> in a mount. Requests that leave it are refused.</summary>
/// <param name="files">The mount that contains the Lua files.</param>
public sealed class MountModuleResolver(IFileMount files) : ILuaModuleResolver
{
    private const long MaxFileBytes = 32L * 1024 * 1024;

    private static readonly char[] _separators = ['/', '\\'];

    /// <inheritdoc />
    public LuaModuleSource? Resolve(string requestedPath, string? requestingModule)
    {
        ArgumentNullException.ThrowIfNull(requestedPath);

        // Garry's Mod looks next to the requesting file first, then from the root.
        var requesterDirectory = Path.GetDirectoryName(requestingModule);
        var sibling = string.IsNullOrEmpty(requesterDirectory)
            ? null
            : TryRead($"{requesterDirectory}/{requestedPath}");
        return sibling ?? TryRead(requestedPath);
    }

    private LuaModuleSource? TryRead(string requestedPath)
    {
        if (Simplify(requestedPath) is not { } path
            || !path.EndsWith(".lua", StringComparison.OrdinalIgnoreCase)
            || files.Find(path) is not { IsDirectory: false, Size: <= MaxFileBytes }
            || files.Read(path) is not { } content)
        {
            return null;
        }

        // The reader also removes a byte order mark.
        using var reader = new StreamReader(new MemoryStream(content));
        return new LuaModuleSource(path, reader.ReadToEnd());
    }

    /// <summary>Resolves the <c>..</c> of a path, which mounts do not accept.</summary>
    /// <returns>The path, or <see langword="null"/> when it leaves the mount.</returns>
    private static string? Simplify(string path)
    {
        if (path.AsSpan().IndexOfAny(':', '\0') >= 0)
        {
            return null;
        }

        var names = new List<string>();
        foreach (var name in path.Split(_separators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (name != "..")
            {
                if (name != ".")
                {
                    names.Add(name);
                }
            }
            else if (names.Count == 0)
            {
                return null;
            }
            else
            {
                names.RemoveAt(names.Count - 1);
            }
        }

        return string.Join('/', names);
    }
}
