namespace Portal.Runtime.Abstractions;

/// <summary>Convenience operations on a runtime.</summary>
public static class LuaRuntimeExtensions
{
    /// <summary>Loads and runs a script, returning syntax errors as a failed result.</summary>
    /// <param name="runtime">The runtime.</param>
    /// <param name="name">The name used in error messages.</param>
    /// <param name="source">The Lua source.</param>
    public static LuaExecutionResult Run(this ILuaRuntime runtime, string name, string source)
    {
        ArgumentNullException.ThrowIfNull(runtime);

        ILuaScript script;
        try
        {
            script = runtime.LoadScript(name, source);
        }
        catch (LuaExecutionException exception)
        {
            return new LuaExecutionResult { Status = LuaExecutionStatus.Failed, Error = exception.Error };
        }

        return script.Execute();
    }
}
