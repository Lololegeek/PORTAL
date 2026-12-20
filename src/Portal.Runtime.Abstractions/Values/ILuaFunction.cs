namespace Portal.Runtime.Abstractions;

/// <summary>A callable Lua function held by host code.</summary>
public interface ILuaFunction
{
    /// <summary>Calls the function inside the execution in progress.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <returns>Every value the function returned.</returns>
    /// <exception cref="LuaExecutionException">The function raised an error.</exception>
    /// <exception cref="InvalidOperationException">No execution is in progress on the runtime.</exception>
    ScriptValue[] Invoke(params ScriptValue[] arguments);
}
