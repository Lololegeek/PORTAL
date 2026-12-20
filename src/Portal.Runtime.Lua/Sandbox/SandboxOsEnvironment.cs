using System.Diagnostics;
using Lua.Platforms;

namespace Portal.Runtime.Lua.Sandbox;

/// <summary>Exposes elapsed time only: no environment variables and no process control.</summary>
internal sealed class SandboxOsEnvironment : ILuaOsEnvironment
{
    private readonly long _start = Stopwatch.GetTimestamp();

    public string? GetEnvironmentVariable(string name) => null;

    public ValueTask Exit(int exitCode, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("process control is denied by the PORTAL sandbox");

    public double GetTotalProcessorTime() => Stopwatch.GetElapsedTime(_start).TotalSeconds;
}
