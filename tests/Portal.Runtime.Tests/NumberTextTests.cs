namespace Portal.Runtime.Tests;

public sealed class NumberTextTests
{
    [Theory]
    [InlineData("tostring(0.1 + 0.2)", "0.3")]
    [InlineData("tostring(1e15)", "1e+15")]
    [InlineData("tostring(123456789012)", "123456789012")]
    [InlineData("tostring(1 / 0), tostring(-1 / 0)", "inf\t-inf")]
    [InlineData("0.1 + 0.2, 1e-5", "0.3\t1e-05")]
    [InlineData("table.concat({ 0.1 + 0.2, 1e15, 'x' }, ' ')", "0.3 1e+15 x")]
    [InlineData("table.concat({ 1, 2, 3, 4 }, ',', 2, 3)", "2,3")]
    public void Numbers_are_written_like_lua_does(string expression, string expected) =>
        Assert.Equal([expected], RuntimeFixture.Run($"print({expression})").ThrowIfFailed().Output);

    [Fact]
    public void Concatenating_a_table_value_is_an_error() =>
        Assert.Contains(
            "invalid value (table) at index 2",
            RuntimeFixture.Run("return table.concat({ 1, {} })").Error?.Message,
            StringComparison.Ordinal);
}
