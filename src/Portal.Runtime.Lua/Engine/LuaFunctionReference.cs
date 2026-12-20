using System.Runtime.CompilerServices;
using Lua;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Engine;

/// <summary>A function handle that compares by the identity of the Lua function.</summary>
internal sealed class LuaFunctionReference(LuaFunction function, LuaSession session) : ILuaFunction
{
    public LuaFunction Function { get; } = function;

    public ScriptValue[] Invoke(params ScriptValue[] arguments) => session.Invoke(Function, arguments);

    public override bool Equals(object? obj) =>
        obj is LuaFunctionReference other && ReferenceEquals(Function, other.Function);

    public override int GetHashCode() => RuntimeHelpers.GetHashCode(Function);
}
