using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua;

namespace Portal.Runtime.Tests;

internal static class RuntimeFixture
{
    public static ILuaRuntime Create(LuaExecutionLimits? limits = null, params ILuaLibrary[] libraries) =>
        new LuaRuntimeFactory().Create(new LuaRuntimeOptions
        {
            Limits = limits ?? LuaExecutionLimits.Default,
            Libraries = libraries,
        });

    public static LuaExecutionResult Run(string source, LuaExecutionLimits? limits = null)
    {
        using var runtime = Create(limits);
        return runtime.Run("test.lua", source);
    }
}
