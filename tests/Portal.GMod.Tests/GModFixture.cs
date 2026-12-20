using Portal.GMod.API;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua;

namespace Portal.GMod.Tests;

internal sealed class GModFixture : IDisposable
{
    public GModFixture(GModEnvironmentOptions? options = null, LuaExecutionLimits? limits = null)
    {
        Environment = new GModEnvironment(options ?? new GModEnvironmentOptions { AllowSimulation = true });
        Runtime = new LuaRuntimeFactory().Create(Environment.CreateRuntimeOptions(limits ?? LuaExecutionLimits.Default));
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

    /// <summary>Evaluates expressions and joins their values with spaces.</summary>
    public static string Evaluate(string expressions) =>
        Output($"print({expressions})").Single().Replace('\t', ' ');

    public void Dispose() => Runtime.Dispose();
}
