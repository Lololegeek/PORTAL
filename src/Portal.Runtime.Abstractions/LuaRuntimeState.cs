namespace Portal.Runtime.Abstractions;

/// <summary>The state of a runtime.</summary>
public enum LuaRuntimeState
{
    /// <summary>The runtime can execute scripts.</summary>
    Ready,

    /// <summary>The runtime is executing.</summary>
    Executing,

    /// <summary>A limit stopped an execution part-way. The runtime must be reset before it is used again.</summary>
    Faulted,

    /// <summary>The runtime was disposed.</summary>
    Disposed,
}
