namespace Portal.Runtime.Abstractions;

/// <summary>A Lua table held by host code. Access is raw: metamethods do not run.</summary>
public interface ILuaTable
{
    /// <summary>The length reported by the <c>#</c> operator, without metamethods.</summary>
    int Length { get; }

    /// <summary>The entries, array part first. Do not add entries while enumerating them.</summary>
    IEnumerable<KeyValuePair<ScriptValue, ScriptValue>> Entries { get; }

    /// <summary>Reads or writes an entry. Writing <see cref="ScriptValue.Nil"/> removes it.</summary>
    /// <param name="key">The key, which cannot be <c>nil</c>.</param>
    ScriptValue this[ScriptValue key] { get; set; }
}
