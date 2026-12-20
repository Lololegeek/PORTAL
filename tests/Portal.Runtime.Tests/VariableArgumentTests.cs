using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

/// <summary>Regression tests: the engine passes leftover stack values after open variable arguments.</summary>
public sealed class VariableArgumentTests
{
    private const string Leftovers = "do local a, b, c, d, e = 1, 2, 3, 4, 5 end ";

    [Theory]
    [InlineData("return (select('#', ...))")]
    [InlineData("return #{ ... }")]
    [InlineData("return select('#', (function(...) return ... end)(...))")]
    [InlineData("return count(...)")]
    [InlineData("for i = 1, 3 do if i == 2 then return (count(...)) end end")]
    [InlineData("local n for i = 1, 3 do n = count(...) end return n")]
    [InlineData("local n for k in pairs({ 1, 2 }) do n = count(...) end return n")]
    [InlineData("local n while not n do n = ... and count(...) or 0 end return n")]
    public void Only_the_real_arguments_are_passed(string body)
    {
        var result = RuntimeFixture.Run(
            "local function count(...) return select('#', ...) end " +
            $"local function f(...) {Leftovers}{body} end return (f('x'))");

        Assert.Equal([ScriptValue.FromNumber(1)], result.ThrowIfFailed().ReturnValues);
    }

    [Fact]
    public void Omitted_parameter_is_nil()
    {
        var result = RuntimeFixture.Run(
            $"local function g(a, b) return b end local function f(...) {Leftovers}return (g(...)) end return f('x')");

        Assert.Equal([ScriptValue.Nil], result.ThrowIfFailed().ReturnValues);
    }

    [Fact]
    public void Error_after_variable_arguments_keeps_its_line_and_variable_name()
    {
        var result = RuntimeFixture.Run("local function f(...)\nlocal t = { ... }\nlocal value\nreturn value.x\nend\nf(1)");

        Assert.Equal(4, result.Error?.Line);
        Assert.Contains("'value'", result.Error?.Message, StringComparison.Ordinal);
    }
}
