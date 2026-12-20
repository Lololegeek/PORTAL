namespace Portal.GMod.Tests;

/// <summary>A directory of Lua files that exists during one test.</summary>
internal sealed class TemporaryLuaDirectory : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("portal-gmod-");

    public string FullPath => _directory.FullName;

    public void Write(string path, string content)
    {
        var file = new FileInfo(Path.Combine(FullPath, path));
        file.Directory!.Create();
        File.WriteAllText(file.FullName, content);
    }

    public void Dispose() => _directory.Delete(recursive: true);
}
