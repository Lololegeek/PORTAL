using Portal.GMod.API;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua;

namespace Portal.GMod.Tests;

internal sealed class GModFixture : IDisposable
{
    public GModFixture(GModEnvironmentOptions? options = null, LuaExecutionLimits? limits = null)
    {
        Environment = new GModEnvironment(options ?? new GModEnvironmentOptions { AllowSimulation = true });
        Runtime = new LuaRuntimeFactory().Create(new LuaRuntimeOptions
        {
            Limits = limits ?? LuaExecutionLimits.Default,
            Libraries = Environment.Libraries,
        });
    }

    public GModEnvironment Environment { get; }

    public ILuaRuntime Runtime { get; }

    public LuaExecutionResult Run(string source) => Runtime.Run("test.lua", source);

    public LuaExecutionResult Advance(double seconds) => Runtime.Execute(() => Environment.Timers.Advance(seconds));

    public static IReadOnlyList<string> Output(string source)
    {
        using var fixture = new GModFixture();
        return fixture.Run(source).ThrowIfFailed().Output;
    }

    public void Dispose() => Runtime.Dispose();
}
