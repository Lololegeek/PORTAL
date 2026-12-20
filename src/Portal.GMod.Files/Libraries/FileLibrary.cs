using System.Text;
using Portal.GMod.Files.Handles;
using Portal.GMod.Files.Mounts;
using Portal.GMod.Files.Paths;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Files.Libraries;

/// <summary>Provides the <c>file</c> library and the <c>File</c> type.</summary>
public sealed class FileLibrary : ILuaLibrary
{
    private readonly GameFileSystem _files;
    private readonly FileOpener _opener;
    private readonly FileHandleType _handles;

    /// <summary>Creates the library.</summary>
    /// <param name="lua">The files of the <c>LUA</c> search path.</param>
    /// <param name="data">The files of the <c>DATA</c> search path.</param>
    /// <param name="registry">The registry that receives the <c>File</c> metatable.</param>
    public FileLibrary(IFileMount lua, IWritableFileMount data, MetaTableRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(lua);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(registry);
        _files = new GameFileSystem(lua, data);
        _opener = new FileOpener(_files);
        _handles = new FileHandleType(registry);
    }

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _handles.Install(context);

        context.Register("file.Open", Open);
        context.Register("file.Read", Read);
        context.Register("file.Write", arguments => [Write(arguments, append: false)]);
        context.Register("file.Append", arguments => [Write(arguments, append: true)]);
        context.Register("file.Exists", arguments => [ScriptValue.FromBoolean(FindEntry(arguments) is not null)]);
        context.Register("file.IsDir", arguments =>
            [ScriptValue.FromBoolean(FindEntry(arguments) is { IsDirectory: true })]);
        context.Register("file.Size", arguments => [ScriptValue.FromNumber(FindEntry(arguments)?.Size ?? -1)]);
        context.Register("file.Time", arguments =>
            [ScriptValue.FromNumber(FindEntry(arguments)?.Modified.ToUnixTimeSeconds() ?? 0)]);
        context.Register("file.Find", arguments => Find(context, arguments));
        context.Register("file.CreateDir", CreateDirectory);
        context.Register("file.Delete", Delete);
        context.Register("file.Rename", Rename);
    }

    private ScriptValue[] Open(HostCallArguments arguments)
    {
        var path = GetText(arguments, 0);
        var mode = GetText(arguments, 1);
        var searchPath = GetText(arguments, 2);
        var handle = mode switch
        {
            "r" or "rb" => _opener.OpenRead(path, searchPath),
            "w" or "wb" => OpenWrite(path, searchPath, append: false),
            "a" or "ab" => OpenWrite(path, searchPath, append: true),
            _ => throw new LuaExecutionException(LuaErrorKind.Runtime, $"file mode '{mode}' is not supported"),
        };
        return [handle is null ? ScriptValue.Nil : _handles.Create(handle)];
    }

    private FileHandle? OpenWrite(string path, string searchPath, bool append) =>
        _files.GetMount(searchPath) == _files.Data ? _opener.OpenWrite(path, append) : null;

    private ScriptValue[] Read(HostCallArguments arguments)
    {
        // Old scripts pass a boolean: true for GAME, false for DATA.
        var searchPath = arguments[1].Kind switch
        {
            ScriptValueKind.Nil or ScriptValueKind.Boolean =>
                arguments[1].IsTruthy ? GameFileSystem.GamePath : GameFileSystem.DataPath,
            _ => GetText(arguments, 1),
        };
        var file = _opener.OpenRead(GetText(arguments, 0), searchPath);
        return
        [
            file is null
                ? ScriptValue.Nil
                : ScriptValue.FromByteString(Encoding.Latin1.GetString(file.Read(file.Size)!)),
        ];
    }

    private ScriptValue Write(HostCallArguments arguments, bool append)
    {
        var content = Encoding.Latin1.GetBytes(arguments.GetString(1));
        return ScriptValue.FromBoolean(
            DataFileName.ForFile(GetText(arguments, 0)) is { } path && _files.Data.Write(path, content, append));
    }

    private FileEntry? FindEntry(HostCallArguments arguments) =>
        _files.Find(GetText(arguments, 0), GetText(arguments, 1));

    private ScriptValue[] Find(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var pattern = GetText(arguments, 0);
        if (_files.GetMount(GetText(arguments, 1)) is not { } mount)
        {
            return [ScriptValue.Nil, ScriptValue.Nil];
        }

        var sorting = arguments[2].IsNil ? string.Empty : GetText(arguments, 2);
        var files = context.CreateTable();
        var directories = context.CreateTable();
        var fileCount = 0;
        var directoryCount = 0;
        foreach (var entry in FileSearch.Run(mount, pattern, sorting))
        {
            context.Charge(1);
            var index = ScriptValue.FromNumber(entry.IsDirectory ? ++directoryCount : ++fileCount);
            (entry.IsDirectory ? directories : files)[index] = ScriptValue.FromText(entry.Name);
        }

        return [ScriptValue.FromTable(files), ScriptValue.FromTable(directories)];
    }

    private ScriptValue[] CreateDirectory(HostCallArguments arguments)
    {
        if (DataFileName.ForDirectory(GetText(arguments, 0)) is { } path)
        {
            _files.Data.CreateDirectory(path);
        }

        return [];
    }

    private ScriptValue[] Delete(HostCallArguments arguments) =>
    [
        ScriptValue.FromBoolean(
            DataFileName.ForDirectory(GetText(arguments, 0)) is { } path && _files.Data.Delete(path)),
    ];

    private ScriptValue[] Rename(HostCallArguments arguments)
    {
        var target = GetText(arguments, 1);
        return
        [
            ScriptValue.FromBoolean(
                DataFileName.ForDirectory(GetText(arguments, 0)) is { } source
                && _files.Data.Find(source) is { } entry
                && (entry.IsDirectory ? DataFileName.ForDirectory(target) : DataFileName.ForFile(target)) is { } name
                && _files.Data.Rename(source, name)),
        ];
    }

    private static string GetText(HostCallArguments arguments, int index) => LuaText.Decode(arguments.GetString(index));
}
