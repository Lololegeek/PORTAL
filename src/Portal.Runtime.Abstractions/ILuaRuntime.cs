namespace Portal.Runtime.Abstractions;

/// <summary>An isolated Lua environment. Instances share no Lua state and are not thread-safe.</summary>
public interface ILuaRuntime : IDisposable
{
    /// <summary>The current state.</summary>
    LuaRuntimeState State { get; }

    /// <summary>The scripts currently loaded.</summary>
    IReadOnlyCollection<ILuaScript> Scripts { get; }

    /// <summary>Compiles a script without running it.</summary>
    /// <param name="name">The name used in error messages.</param>
    /// <param name="source">The Lua source.</param>
    /// <exception cref="LuaExecutionException">The source has a syntax error.</exception>
    ILuaScript LoadScript(string name, string source);

    /// <summary>
    /// Runs host code that calls into Lua, such as advancing timers, under the same limits as a script.
    /// </summary>
    /// <param name="action">The code to run.</param>
    LuaExecutionResult Execute(Action action);

    /// <summary>Discards all Lua state, unloads every script and reinstalls the libraries.</summary>
    void Reset();
}
