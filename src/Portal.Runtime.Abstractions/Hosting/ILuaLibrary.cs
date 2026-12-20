namespace Portal.Runtime.Abstractions;

/// <summary>Adds host functions to a runtime. One instance belongs to exactly one runtime.</summary>
public interface ILuaLibrary
{
    /// <summary>
    /// Installs the library in a fresh Lua environment, discarding any state from a previous installation.
    /// Called when the runtime is created and after every reset.
    /// </summary>
    /// <param name="context">The environment to extend.</param>
    void Install(ILuaExecutionContext context);

    /// <summary>Releases everything the given script registered.</summary>
    /// <param name="script">The script being unloaded.</param>
    void OnScriptUnloaded(ILuaScript script)
    {
    }
}
