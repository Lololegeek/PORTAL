using System.Globalization;

namespace Portal.Runtime.Sandbox;

/// <summary>Builds the environment variables of the worker process.</summary>
internal static class SandboxEnvironment
{
    // Only what .NET needs to start. Anything else could expose the host's secrets to the worker.
    private static readonly string[] _inherited =
    [
        "PATH", "SystemRoot", "windir", "TEMP", "TMP", "TMPDIR", "HOME", "USERPROFILE",
        "DOTNET_ROOT", "DOTNET_ROOT_X64", "DOTNET_ROOT_ARM64", "DOTNET_ROOT(x86)",
    ];

    public static void Apply(IDictionary<string, string?> environment, long maxHeapBytes)
    {
        foreach (var name in environment.Keys.ToArray())
        {
            if (!_inherited.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                environment.Remove(name);
            }
        }

        environment["DOTNET_GCHeapHardLimit"] = maxHeapBytes.ToString("X", CultureInfo.InvariantCulture);
        environment["DOTNET_gcServer"] = "0";
        environment["DOTNET_DbgEnableMiniDump"] = "0";
        environment["DOTNET_EnableDiagnostics"] = "0";
    }
}
