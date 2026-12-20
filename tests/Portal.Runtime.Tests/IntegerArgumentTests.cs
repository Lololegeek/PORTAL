namespace Portal.Runtime.Tests;

/// <summary>LuaJIT drops the fraction of positions and counts, where Lua 5.2 raises an error.</summary>
public sealed class IntegerArgumentTests
{
    [Theory]
    [InlineData("string.sub('abcdef', 1, 5 / 2)", "ab")]
    [InlineData("('abc'):byte(1.9)", "97")]
    [InlineData("string.char(65.7)", "A")]
    [InlineData("string.rep('a', 2.5)", "aa")]
    [InlineData("string.find('aXa', 'a', 2.5)", "3\t3")]
    [InlineData("string.match('ab', '.', 2.5)", "b")]
    [InlineData("(string.gsub('aaa', 'a', 'b', 1.5))", "baa")]
    [InlineData("table.remove({ 1, 2, 3 }, 1.5)", "1")]
    [InlineData("unpack({ 1, 2, 3 }, 1.5, 2.5)", "1\t2")]
    [InlineData("table.concat({ 1, 2, 3 }, ',', 1.5, 2.5)", "1,2")]
    [InlineData("math.random(1, 1.5), math.random(1.5)", "1\t1")]
    public void Fraction_is_dropped(string expression, string expected) =>
        Assert.Equal([expected], RuntimeFixture.Run($"print({expression})").ThrowIfFailed().Output);

    [Fact]
    public void Insert_only_changes_the_position() =>
        Assert.Equal(["2.5\t1\t1.5"], RuntimeFixture.Run(
            "local t = { 1 } table.insert(t, 1.5) table.insert(t, 1.5, 2.5) print(unpack(t))").ThrowIfFailed().Output);
}
