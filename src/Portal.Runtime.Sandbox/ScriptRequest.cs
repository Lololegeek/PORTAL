using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Sandbox;

/// <summary>Describes a script to run in a fresh runtime.</summary>
public sealed record ScriptRequest
{
    /// <summary>The name used in error messages.</summary>
    public required string Name { get; init; }

    /// <summary>The Lua source.</summary>
    public required string Source { get; init; }

    /// <summary>The directory <c>include</c> may read from, or <see langword="null"/> to refuse includes.</summary>
    public string? IncludeRoot { get; init; }

    /// <summary>The side the script runs on.</summary>
    public ScriptRealm Realm { get; init; } = ScriptRealm.Server;

    /// <summary>The virtual time, in seconds, to let timers run after the script.</summary>
    public double AdvanceSeconds { get; init; }

    /// <summary>The limits applied inside the runtime.</summary>
    public LuaExecutionLimits Limits { get; init; } = LuaExecutionLimits.Default;
}
