namespace Portal.CLI.Infrastructure;

/// <summary>Reads the Lua files given on the command line.</summary>
internal static class ScriptSource
{
    /// <exception cref="CliException">The file cannot be read.</exception>
    public static async Task<string> ReadAsync(FileInfo file, CancellationToken cancellationToken)
    {
        try
        {
            return await File.ReadAllTextAsync(file.FullName, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new CliException($"cannot read script: {exception.Message}");
        }
    }
}
