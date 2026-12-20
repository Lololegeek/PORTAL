using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class ScriptExecutionTests
{
    [Fact]
    public void Valid_script_returns_its_values()
    {
        var result = RuntimeFixture.Run("return 1 + 1, 'text', true, nil");

        Assert.True(result.IsSuccess);
        Assert.Equal(
            [ScriptValue.FromNumber(2), ScriptValue.FromText("text"), ScriptValue.FromBoolean(true), ScriptValue.Nil],
            result.ReturnValues);
    }

    [Fact]
    public void Print_is_captured_line_by_line()
    {
        var result = RuntimeFixture.Run("print('a', 1, nil, true) print() print('x\\ny')");

        Assert.Equal(["a\t1\tnil\ttrue", "", "x", "y"], result.Output);
    }

    [Fact]
    public void Print_uses_the_tostring_metamethod()
    {
        var result = RuntimeFixture.Run("print(setmetatable({}, { __tostring = function() return 'custom' end }))");

        Assert.Equal(["custom"], result.Output);
    }

    [Fact]
    public void Strings_are_utf8_bytes_like_in_lua()
    {
        var result = RuntimeFixture.Run("print('é', #'é')");

        Assert.Equal(["é\t2"], result.Output);
    }

    [Fact]
    public void Syntax_error_is_reported_with_its_line()
    {
        var result = RuntimeFixture.Run("local a = 1\nlocal b = = 2");

        Assert.Equal(LuaExecutionStatus.Failed, result.Status);
        Assert.Equal(LuaErrorKind.Syntax, result.Error?.Kind);
        Assert.Equal("test.lua", result.Error?.ScriptName);
        Assert.Equal(2, result.Error?.Line);
    }

    [Fact]
    public void Runtime_error_is_reported_with_its_position_and_prior_output()
    {
        var result = RuntimeFixture.Run("print('before')\nerror('boom')");

        Assert.Equal(LuaExecutionStatus.Failed, result.Status);
        Assert.Equal(new LuaError(LuaErrorKind.Runtime, "test.lua:2: boom", "test.lua", 2), result.Error);
        Assert.Equal(["before"], result.Output);
    }

    [Fact]
    public void Non_ascii_script_names_survive_in_errors()
    {
        using var runtime = RuntimeFixture.Create();

        var result = runtime.Run("métier.lua", "error('échec')");

        Assert.Equal("métier.lua:1: échec", result.Error?.Message);
    }

    [Fact]
    public void Runtime_stays_usable_after_a_script_error()
    {
        using var runtime = RuntimeFixture.Create();

        runtime.Run("a.lua", "error('boom')");

        Assert.True(runtime.Run("b.lua", "return 1").IsSuccess);
    }

    [Fact]
    public void ThrowIfFailed_throws_the_error()
    {
        var exception = Assert.Throws<LuaExecutionException>(() => RuntimeFixture.Run("error('boom')").ThrowIfFailed());

        Assert.Equal("test.lua:1: boom", exception.Message);
    }
}
