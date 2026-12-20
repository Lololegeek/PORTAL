namespace Portal.Runtime.Abstractions;

/// <summary>A compiled script that belongs to a runtime.</summary>
public interface ILuaScript
{
    /// <summary>The name used in error messages.</summary>
    string Name { get; }

    /// <summary>Whether the script can still be executed.</summary>
    bool IsLoaded { get; }

    /// <summary>Runs the script. Script errors are returned, not thrown.</summary>
    /// <exception cref="InvalidOperationException">
    /// The script is unloaded, or the runtime is faulted or already executing.
    /// </exception>
    LuaExecutionResult Execute();

    /// <summary>
    /// Releases the script along with the hooks and timers it registered.
    /// Global variables it assigned are kept; reset the runtime to clear them.
    /// </summary>
    void Unload();
}
