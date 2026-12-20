using System.Collections.Frozen;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Files.Paths;

/// <summary>Finds the mount behind each Garry's Mod search path, such as <c>DATA</c>.</summary>
internal sealed class GameFileSystem
{
    public const string DataPath = "DATA";
    public const string GamePath = "GAME";

    /// <summary>The largest file scripts can read.</summary>
    private const long MaxFileBytes = 64L * 1024 * 1024;

    /// <summary>Search paths of Garry's Mod that PORTAL cannot serve.</summary>
    private static readonly FrozenSet<string> _unsupported = new[]
    {
        "LuaMenu", "DOWNLOAD", "BASE_PATH", "EXECUTABLE_PATH", "MOD_WRITE", "GAME_WRITE", "DEFAULT_WRITE_PATH",
        "THIRDPARTY", "WORKSHOP", "BSP", "GAMEBIN",
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, IFileMount> _mounts;

    /// <param name="lua">The Lua files.</param>
    /// <param name="data">The data directory.</param>
    public GameFileSystem(IFileMount lua, IWritableFileMount data)
    {
        Data = data;
        var game = new CombinedMount(
            new Dictionary<string, IFileMount>(StringComparer.OrdinalIgnoreCase) { ["lua"] = lua, ["data"] = data },
            TimeProvider.System.GetUtcNow());
        _mounts = new(StringComparer.OrdinalIgnoreCase)
        {
            [DataPath] = data,
            ["LUA"] = lua,
            ["lsv"] = lua,
            ["lcl"] = lua,
            [GamePath] = game,
            ["MOD"] = game,
            ["garrysmod"] = game,
        };
    }

    public IWritableFileMount Data { get; }

    /// <summary>Finds a mount.</summary>
    /// <param name="searchPath">The name of the search path.</param>
    /// <returns>The mount, or <see langword="null"/> when Garry's Mod does not know the path either.</returns>
    /// <exception cref="LuaExecutionException">PORTAL does not support this path.</exception>
    public IFileMount? GetMount(string searchPath)
    {
        if (_unsupported.Contains(searchPath))
        {
            throw new LuaExecutionException(
                LuaErrorKind.UnsupportedApi,
                $"Garry's Mod search path '{searchPath}' is not supported by PORTAL");
        }

        return _mounts.GetValueOrDefault(searchPath);
    }

    /// <summary>Finds a file or a directory.</summary>
    public FileEntry? Find(string path, string searchPath) =>
        GetMount(searchPath) is { } mount && FilePath.Normalize(path) is { } normalized ? mount.Find(normalized) : null;

    /// <summary>Reads a file.</summary>
    /// <returns>The contents, or <see langword="null"/> when the file does not exist or cannot be read.</returns>
    /// <exception cref="LuaExecutionException">The file is too large.</exception>
    public byte[]? Read(string path, string searchPath)
    {
        if (Find(path, searchPath) is not { IsDirectory: false } entry)
        {
            return null;
        }

        return entry.Size <= MaxFileBytes
            ? GetMount(searchPath)!.Read(FilePath.Normalize(path)!)
            : throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                $"file '{path}' is larger than the limit of {MaxFileBytes} bytes");
    }
}
