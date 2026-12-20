using Portal.GMod.Files.Mounts;
using Portal.GMod.Gamemodes;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Modules;

/// <summary>Lets the host run the Lua files that scripts can include.</summary>
internal sealed class ScriptFiles(IFileMount mount, ILuaModuleResolver? resolver, FileTracker tracker) : IScriptFiles
{
    public bool Exists(string path) => mount.Find(path) is { IsDirectory: false };

    public IReadOnlyList<string> ListFiles(string directory) => List(directory, areDirectories: false);

    public IReadOnlyList<string> ListDirectories(string directory) => List(directory, areDirectories: true);

    public void Run(ILuaExecutionContext context, string path)
    {
        var module = resolver?.Resolve(path, null)
            ?? throw new LuaExecutionException(LuaErrorKind.Runtime, $"couldn't run file '{path}': file not found");
        tracker.Run(module.Name, context.Compile(module.Name, module.Source));
    }

    private List<string> List(string directory, bool areDirectories) =>
    [
        .. mount.List(directory)
            .Where(entry => entry.IsDirectory == areDirectories)
            .Select(entry => entry.Name)
            .Order(StringComparer.OrdinalIgnoreCase),
    ];
}
