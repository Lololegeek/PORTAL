using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Model;

/// <summary>A function to call when an entity is removed.</summary>
/// <param name="Identifier">What identifies the callback on its entity.</param>
/// <param name="Function">The function.</param>
/// <param name="Arguments">The arguments that follow the entity.</param>
/// <param name="Owner">The script that added the callback, if any.</param>
internal sealed record RemovalCallback(
    ScriptValue Identifier,
    ILuaFunction Function,
    ScriptValue[] Arguments,
    ILuaScript? Owner);
