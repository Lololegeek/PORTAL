namespace Portal.Integration.Tests;

/// <summary>A script in its own temporary directory.</summary>
internal sealed class TemporaryScript : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("portal-cli-");

    public TemporaryScript(string source, string name = "script.lua")
    {
        FilePath = Path.Combine(_directory.FullName, name);
        File.WriteAllText(FilePath, source);
    }

    public string FilePath { get; }

    public string DirectoryPath => _directory.FullName;

    public void Dispose() => _directory.Delete(recursive: true);
}
