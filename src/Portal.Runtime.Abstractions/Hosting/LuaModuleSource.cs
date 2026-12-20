namespace Portal.Runtime.Abstractions;

/// <summary>The source of a resolved Lua file.</summary>
/// <param name="Name">The canonical name, relative to the module root and using forward slashes.</param>
/// <param name="Source">The Lua source.</param>
public sealed record LuaModuleSource(string Name, string Source);
