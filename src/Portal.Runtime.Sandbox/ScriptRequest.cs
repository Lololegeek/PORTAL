using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Sandbox;

/// <summary>Describes a script to run in a fresh runtime.</summary>
public sealed record ScriptRequest
{
    /// <summary>The name used in error messages.</summary>
    public required string Name { get; init; }

    /// <summary>The Lua source.</summary>
    public required string Source { get; init; }

    /// <summary>The directory whose Lua files scripts may read, or <see langword="null"/> to refuse includes.</summary>
    public string? IncludeRoot { get; init; }

    /// <summary>
    /// The directory the <c>file</c> library may change, or <see langword="null"/> to keep files in memory.
    /// </summary>
    public string? DataDirectory { get; init; }

    /// <summary>
    /// The server to start before the script, or <see langword="null"/>. Its files then replace the include root.
    /// </summary>
    public ServerRequest? Server { get; init; }

    /// <summary>The side the script runs on.</summary>
    public ScriptRealm Realm { get; init; } = ScriptRealm.Server;

    /// <summary>The names of the players that join after the script, in order.</summary>
    public IReadOnlyList<string> Players { get; init; } = [];

    /// <summary>
    /// Whether to run the client of each player too, and to deliver the messages of the <c>net</c> library. A client
    /// runs the same script, or the same gamemode without the script.
    /// </summary>
    public bool SimulateClients { get; init; }

    /// <summary>The virtual time, in seconds, to let timers run after the script.</summary>
    public double AdvanceSeconds { get; init; }

    /// <summary>The limits applied inside the runtime.</summary>
    public LuaExecutionLimits Limits { get; init; } = LuaExecutionLimits.Default;
}
