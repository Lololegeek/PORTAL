namespace Portal.Runtime.Abstractions;

/// <summary>Describes a Lua engine.</summary>
/// <param name="Name">The engine name.</param>
/// <param name="Version">The engine version.</param>
/// <param name="Language">The Lua dialect it executes.</param>
public sealed record LuaEngineInfo(string Name, string Version, string Language);
