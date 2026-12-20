using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API.Libraries;

/// <summary>Provides <c>IsValid</c>.</summary>
internal sealed class ValidityLibrary : ILuaLibrary
{
    public void Install(ILuaExecutionContext context) => context.Register(
        "IsValid",
        arguments => [ScriptValue.FromBoolean(ObjectValidity.IsValid(context, arguments[0]))]);
}
