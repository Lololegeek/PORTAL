using Lua.IO;

namespace Portal.Runtime.Lua.Sandbox;

/// <summary>Refuses every file operation. Reached only if a library escapes the allowlist.</summary>
internal sealed class DeniedFileSystem : ILuaFileSystem
{
    public bool IsReadable(string path) => false;

    public ValueTask<ILuaStream> Open(string path, LuaFileOpenMode mode, CancellationToken cancellationToken) =>
        throw Denied();

    public ValueTask Rename(string oldName, string newName, CancellationToken cancellationToken) => throw Denied();

    public ValueTask Remove(string path, CancellationToken cancellationToken) => throw Denied();

    public string GetTempFileName() => throw Denied();

    public ValueTask<ILuaStream> OpenTempFileStream(CancellationToken cancellationToken) => throw Denied();

    private static IOException Denied() => new("file access is denied by the PORTAL sandbox");
}
