namespace Portal.GMod.Tests.Utilities;

public sealed class BitFunctionTests
{
    /// <summary>The results are signed 32-bit integers.</summary>
    [Theory]
    [InlineData("bit.band(12, 10), bit.bor(12, 10), bit.bxor(12, 10), bit.bnot(0)", "8 14 6 -1")]
    [InlineData("bit.band(15, 7, 3), bit.bor(1, 2, 4)", "3 7")]
    [InlineData("bit.lshift(1, 4), bit.lshift(1, 31), bit.lshift(1, 32)", "16 -2147483648 1")]
    [InlineData("bit.rshift(-1, 28), bit.arshift(-16, 2)", "15 -4")]
    [InlineData("bit.rol(0x12345678, 8) == 0x34567812, bit.ror(0x12345678, 8) == 0x78123456", "true true")]
    [InlineData("bit.bswap(0x12345678) == 0x78563412", "true")]
    [InlineData("bit.tobit(0xffffffff), bit.tobit(2 ^ 32 + 5)", "-1 5")]
    [InlineData("bit.tohex(255), bit.tohex(255, 4), bit.tohex(255, -4)", "000000ff 00ff 00FF")]
    public void Expression_matches_luajit(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));
}
