namespace Portal.Runtime.Sandbox;

/// <summary>Configures the worker process.</summary>
public sealed record SandboxProcessOptions
{
    /// <summary>The executable that runs <see cref="SandboxWorker"/>.</summary>
    public required string FileName { get; init; }

    /// <summary>The arguments of the executable.</summary>
    public IReadOnlyList<string> Arguments { get; init; } = [];

    /// <summary>The managed heap limit of the worker. The .NET runtime enforces it.</summary>
    public long MaxHeapBytes { get; init; } = 512L * 1024 * 1024;

    /// <summary>The time allowed on top of the script's own limit, for the worker to start and report.</summary>
    public TimeSpan GracePeriod { get; init; } = TimeSpan.FromSeconds(5);
}
