using Portal.GMod.API;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Files;

/// <summary>A runtime whose data directory is in memory or on the disk.</summary>
internal sealed class FileFixture : IDisposable
{
    private readonly TemporaryLuaDirectory _directory = new();
    private readonly GModFixture _runtime;

    public FileFixture(bool onDisk, long capacity = 1024 * 1024)
    {
        DataPath = Path.Combine(_directory.FullPath, "data");
        _runtime = new GModFixture(new GModEnvironmentOptions
        {
            LuaFiles = new DirectoryFileMount(Path.Combine(_directory.FullPath, "lua"), ".lua"),
            DataFiles = onDisk ? new WritableDirectoryMount(DataPath, capacity) : new MemoryFileMount(capacity),
        });
    }

    /// <summary>The data directory, when it is on the disk.</summary>
    public string DataPath { get; }

    public void AddLua(string path, string content) => _directory.Write("lua/" + path, content);

    public LuaExecutionResult Run(string source) => _runtime.Run(source);

    /// <summary>Runs a script that prints one line and returns it with spaces between the values.</summary>
    public string Print(string source) => Run(source).ThrowIfFailed().Output.Single().Replace('\t', ' ');

    public void Dispose()
    {
        _runtime.Dispose();
        _directory.Dispose();
    }
}
