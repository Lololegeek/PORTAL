using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class HostFunctionTests
{
    private static LuaExecutionResult RunWith(string name, HostFunction function, string source)
    {
        using var runtime = RuntimeFixture.Create(null, new DelegateLibrary(context => context.Register(name, function)));
        return runtime.Run("test.lua", source);
    }

    [Fact]
    public void Values_round_trip_unchanged()
    {
        var result = RunWith(
            "echo",
            arguments => arguments.From(0),
            """
            local t, f, co = {}, function() end, coroutine.create(function() end)
            local a, b, c, d, e, g = echo(t, f, co, "\0\255", 1.5, false)
            print(a == t, b == f, c == co, d == "\0\255", e == 1.5, g == false)
            print(select("#", echo(nil, nil)))
            """);

        Assert.Equal(["true\ttrue\ttrue\ttrue\ttrue\ttrue", "2"], result.Output);
    }

    [Fact]
    public void Host_error_is_positioned_and_can_be_caught()
    {
        HostFunction fail = _ => throw new LuaExecutionException(LuaErrorKind.UnsupportedApi, "not supported");

        Assert.Equal(
            ["false\ttest.lua:1: not supported"],
            RunWith("fail", fail, "print(pcall(function() fail() end))").Output);
        Assert.Equal(
            new LuaError(LuaErrorKind.UnsupportedApi, "test.lua:2: not supported", "test.lua", 2),
            RunWith("fail", fail, "\nfail()").Error);
    }

    [Fact]
    public void Error_objects_cross_host_calls_unchanged()
    {
        var result = RunWith(
            "call",
            arguments => arguments.GetFunction(0).Invoke(),
            "local ok, e = pcall(call, function() error({ code = 7 }) end) print(ok, e.code)");

        Assert.Equal(["false\t7"], result.Output);
    }

    [Fact]
    public void Error_position_is_not_repeated_across_host_calls()
    {
        var result = RunWith(
            "call",
            arguments => arguments.GetFunction(0).Invoke(),
            "call(function() call(function() error('boom') end) end)");

        Assert.Equal("test.lua:1: boom", result.Error?.Message);
    }

    [Fact]
    public void Yield_cannot_cross_a_host_call()
    {
        var result = RunWith(
            "call",
            arguments => arguments.GetFunction(0).Invoke(),
            "print(coroutine.resume(coroutine.create(function() call(coroutine.yield) end)))");

        Assert.StartsWith("false\t", result.Output[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("f()", "bad argument #1 to 'f' (number expected, got no value)")]
    [InlineData("f('x')", "bad argument #1 to 'f' (number expected, got string)")]
    public void Bad_arguments_use_the_lua_message(string source, string expected)
    {
        var result = RunWith("f", arguments => [ScriptValue.FromNumber(arguments.GetNumber(0))], source);

        Assert.Equal($"test.lua:1: {expected}", result.Error?.Message);
    }

    [Fact]
    public void Functions_cannot_be_invoked_outside_an_execution()
    {
        using var runtime = RuntimeFixture.Create();
        runtime.Run("a.lua", "return print").ReturnValues[0].TryGetFunction(out var print);

        Assert.Throws<InvalidOperationException>(() => print!.Invoke());
    }
}
