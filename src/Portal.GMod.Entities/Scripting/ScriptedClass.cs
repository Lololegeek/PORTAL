using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Scripting;

/// <summary>A class written in Lua.</summary>
/// <param name="Kind">The registry that holds the class.</param>
/// <param name="Members">A copy of the functions and values of the class, for one entity.</param>
internal sealed record ScriptedClass(ScriptedKind Kind, ILuaTable Members);
