using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class StringFormatTests
{
    [Theory]
    [InlineData("'%d %i', 3.9, -3.9", "3 -3")]
    [InlineData("'%5d|%-5d|%05d|%+d', 42, 42, -42, 42", "   42|42   |-0042|+42")]
    [InlineData("'%.3d', 5", "005")]
    [InlineData("'%x %X %#x %o', 255, 255, 255, 8", "ff FF 0xff 10")]
    [InlineData("'%f %.2f %.0f', 1.5, 1.005, 2.5", "1.500000 1.00 2")]
    [InlineData("'%.0f %.0f %.1f', 0.5, 1.5, 0.25", "0 2 0.2")]
    [InlineData("'%e %.1e', 12345.678, 0.00012", "1.234568e+04 1.2e-04")]
    [InlineData("'%g %g %g', 0.1, 1e20, 100000", "0.1 1e+20 100000")]
    [InlineData("'%f %d%%', 1 / 0, 50", "inf 50%")]
    [InlineData("'%s %s %s', 1, true, nil", "1 true nil")]
    [InlineData("'%5s|%-5s|%.2s', 'ab', 'ab', 'abcdef'", "   ab|ab   |ab")]
    [InlineData("'%c%c', 72, 105", "Hi")]
    [InlineData("'%q', 'a\"b\\0'", "\"a\\\"b\\0\"")]
    [InlineData("'%d', '12'", "12")]
    public void Format_follows_c_rules(string arguments, string expected) =>
        Assert.Equal([expected], RuntimeFixture.Run($"print(string.format({arguments}))").ThrowIfFailed().Output);

    [Theory]
    [InlineData("'%y', 1")]
    [InlineData("'%d'")]
    [InlineData("'%d', 'abc'")]
    [InlineData("'%'")]
    [InlineData("'%999d', 1")]
    public void Wrong_use_is_an_error(string arguments) =>
        Assert.Equal(LuaErrorKind.Runtime, RuntimeFixture.Run($"string.format({arguments})").Error?.Kind);
}
