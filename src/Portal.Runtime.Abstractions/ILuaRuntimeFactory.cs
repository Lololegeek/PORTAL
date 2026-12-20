namespace Portal.Runtime.Abstractions;

/// <summary>Creates runtimes for one Lua engine.</summary>
public interface ILuaRuntimeFactory
{
    /// <summary>A description of the engine.</summary>
    LuaEngineInfo Engine { get; }

    /// <summary>Creates an isolated runtime.</summary>
    /// <param name="options">The configuration.</param>
    ILuaRuntime Create(LuaRuntimeOptions options);
}
