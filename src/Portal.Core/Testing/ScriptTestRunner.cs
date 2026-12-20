using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Testing;

/// <summary>
/// Runs every Lua file of a directory as a test. A script passes when it completes without errors and,
/// if a file named <c>script.expected.txt</c> stands next to <c>script.lua</c>, prints exactly its contents.
/// </summary>
/// <param name="executor">Runs the scripts.</param>
public sealed class ScriptTestRunner(IScriptExecutor executor)
{
    /// <summary>Runs the tests in alphabetical order.</summary>
    /// <param name="directory">The directory, searched recursively. Scripts can include files from it.</param>
    /// <param name="realm">The side the scripts run on.</param>
    /// <param name="limits">The limits applied to each script.</param>
    /// <param name="cancellationToken">Cancels the run.</param>
    /// <exception cref="DirectoryNotFoundException">The directory does not exist.</exception>
    public async Task<IReadOnlyList<ScriptTestOutcome>> RunAsync(
        string directory,
        ScriptRealm realm,
        LuaExecutionLimits limits,
        CancellationToken cancellationToken)
    {
        var root = Path.GetFullPath(directory);
        var files = Directory.GetFiles(root, "*.lua", SearchOption.AllDirectories);
        Array.Sort(files, StringComparer.Ordinal);

        var outcomes = new List<ScriptTestOutcome>(files.Length);
        foreach (var file in files)
        {
            outcomes.Add(await RunFileAsync(root, file, realm, limits, cancellationToken));
        }

        return outcomes;
    }

    private async Task<ScriptTestOutcome> RunFileAsync(
        string root,
        string file,
        ScriptRealm realm,
        LuaExecutionLimits limits,
        CancellationToken cancellationToken)
    {
        var request = new ScriptRequest
        {
            Name = Path.GetRelativePath(root, file).Replace('\\', '/'),
            Source = await File.ReadAllTextAsync(file, cancellationToken),
            IncludeRoot = root,
            Realm = realm,
            Limits = limits,
        };
        var result = await executor.ExecuteAsync(request, cancellationToken);
        var failure = FindFailure(result, await ReadExpectedOutputAsync(file, cancellationToken));
        return new ScriptTestOutcome(request.Name, failure is null, failure, result);
    }

    private static async Task<string[]?> ReadExpectedOutputAsync(string file, CancellationToken cancellationToken)
    {
        var expectedFile = Path.ChangeExtension(file, ".expected.txt");
        return File.Exists(expectedFile) ? await File.ReadAllLinesAsync(expectedFile, cancellationToken) : null;
    }

    private static string? FindFailure(LuaExecutionResult result, string[]? expectedOutput)
    {
        var error = result.Error ?? (result.NonFatalErrors.Count > 0 ? result.NonFatalErrors[0] : null);
        if (error is not null)
        {
            return error.Message;
        }

        if (expectedOutput is null)
        {
            return null;
        }

        for (var i = 0; i < Math.Max(expectedOutput.Length, result.Output.Count); i++)
        {
            var expected = i < expectedOutput.Length ? $"'{expectedOutput[i]}'" : "end of output";
            var actual = i < result.Output.Count ? $"'{result.Output[i]}'" : "end of output";
            if (expected != actual)
            {
                return $"output line {i + 1}: expected {expected}, got {actual}";
            }
        }

        return null;
    }
}
