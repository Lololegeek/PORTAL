using Lua;

namespace Portal.Runtime.Lua.Engine;

/// <summary>A host object as the engine sees it. The same instance is used on both sides, which keeps identity.</summary>
internal sealed class LuaUserDataReference(object value, LuaTable metatable)
    : ILuaUserData, Abstractions.ILuaUserData
{
    public object Value { get; } = value;

    public LuaTable? Metatable { get; set; } = metatable;
}
