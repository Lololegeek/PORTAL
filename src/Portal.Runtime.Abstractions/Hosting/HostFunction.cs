namespace Portal.Runtime.Abstractions;

/// <summary>A function implemented by the host and callable from Lua.</summary>
/// <param name="arguments">The arguments of the call.</param>
/// <returns>The values returned to Lua.</returns>
public delegate ScriptValue[] HostFunction(HostCallArguments arguments);
