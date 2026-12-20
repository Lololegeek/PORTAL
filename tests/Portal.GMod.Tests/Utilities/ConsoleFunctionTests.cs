namespace Portal.GMod.Tests.Utilities;

public sealed class ConsoleFunctionTests
{
    [Fact]
    public void Msg_does_not_end_the_line() =>
        Assert.Equal(["ab1", "c"], GModFixture.Output("Msg('a', 'b') MsgN(1) MsgC(Color(255, 0, 0), 'c', '\\n')"));

    [Fact]
    public void PrintTable_sorts_keys_and_indents_nested_tables() =>
        Assert.Equal(
            ["[1]\t=\tx", "[\"a\"]:", "\t\t[\"b\"]\t=\t2", "[\"z\"]\t=\ttrue"],
            GModFixture.Output("PrintTable({ 'x', z = true, a = { b = 2 } })"));

    [Fact]
    public void PrintTable_stops_at_a_cycle()
    {
        var output = GModFixture.Output("local t = {} t.self = t PrintTable(t)");

        Assert.StartsWith("[\"self\"]\t=\ttable: ", Assert.Single(output), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ErrorNoHalt")]
    [InlineData("ErrorNoHaltWithStack")]
    [InlineData("Error")]
    public void Reported_error_does_not_stop_the_script(string function)
    {
        using var fixture = new GModFixture();

        var result = fixture.Run($"{function}('broken ', 5, '\\n') print('after')").ThrowIfFailed();

        Assert.Equal(["after"], result.Output);
        Assert.Equal("test.lua:1: broken 5", Assert.Single(result.NonFatalErrors).Message);
    }
}
