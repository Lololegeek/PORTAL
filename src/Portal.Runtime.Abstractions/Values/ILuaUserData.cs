namespace Portal.Runtime.Abstractions;

/// <summary>A host object that Lua code can hold but not look into, except through its metatable.</summary>
public interface ILuaUserData
{
    /// <summary>The host object.</summary>
    object Value { get; }
}
