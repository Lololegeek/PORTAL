using Portal.Runtime.Abstractions;

namespace Portal.GMod.Hooks;

/// <summary>A callback attached to an event.</summary>
/// <param name="EventName">The event, as a Lua byte string.</param>
/// <param name="Identifier">A string, or an object with an <c>IsValid</c> method.</param>
/// <param name="Callback">The function to call.</param>
/// <param name="Owner">The script that added the hook, if any.</param>
public sealed record HookRegistration(
    string EventName,
    ScriptValue Identifier,
    ILuaFunction Callback,
    ILuaScript? Owner);
