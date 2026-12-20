namespace Portal.Runtime.Abstractions;

/// <summary>A Lua table held by host code. Access is raw: metamethods do not run.</summary>
public interface ILuaTable
{
    /// <summary>Reads or writes an entry. Writing <see cref="ScriptValue.Nil"/> removes it.</summary>
    /// <param name="key">The key, which cannot be <c>nil</c>.</param>
    ScriptValue this[ScriptValue key] { get; set; }
}
