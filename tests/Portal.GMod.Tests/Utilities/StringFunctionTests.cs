namespace Portal.GMod.Tests.Utilities;

public sealed class StringFunctionTests
{
    [Theory]
    [InlineData("('abc')[2], ('abc'):GetChar(3), ('abc'):SetChar(2, 'X')", "b c aXc")]
    [InlineData("('abcdef'):Left(2), ('abcdef'):Right(2)", "ab ef")]
    [InlineData("('abc'):StartsWith('ab'), ('abc'):StartWith('b'), ('abc'):EndsWith('bc')", "true false true")]
    [InlineData("('  a b '):Trim() .. '|', ('xxaxx'):Trim('x'), ('..a..'):Trim('.')", "a b| a a")]
    [InlineData("('xxa'):TrimLeft('x'), ('axx'):TrimRight('x')", "a a")]
    [InlineData("table.concat(string.Explode(',', 'a,b,,c'), '|')", "a|b||c")]
    [InlineData("table.concat(string.Explode('%d', 'a1b2c', true), '|')", "a|b|c")]
    [InlineData("table.concat(('a.b.c'):Split('.'), '|'), table.concat(('abc'):ToTable(), '|')", "a|b|c a|b|c")]
    [InlineData("string.Implode('-', { 1, 2, 3 }), ('a.b.c'):Replace('.', '%1')", "1-2-3 a%1b%1c")]
    [InlineData("('a.b*c'):PatternSafe()", "a%.b%*c")]
    [InlineData("('a/b/file.tar.gz'):GetExtensionFromFilename(), ('a/b.txt'):StripExtension()", "gz a/b")]
    [InlineData("('a/b/c.lua'):GetPathFromFilename(), ('a/b/c.lua'):GetFileFromFilename()", "a/b/ c.lua")]
    [InlineData("string.NiceSize(500), string.NiceSize(1500), string.NiceSize(2500000)", "500 Bytes 1.5 KB 2.5 MB")]
    [InlineData("string.NiceTime(1), string.NiceTime(59), string.NiceTime(7200)", "1 second 59 seconds 2 hours")]
    [InlineData("string.ToMinutesSeconds(75), string.ToMinutesSecondsMilliseconds(75.5)", "01:15 01:15:500")]
    [InlineData("string.FormattedTime(3661).h, string.FormattedTime(3661, '%02i:%02i')", "1 01:01")]
    [InlineData("string.Comma(1234567), string.Comma(-1234.5), string.Comma(1234567, '.')", "1,234,567 -1,234.5 1.234.567")]
    [InlineData("string.CardinalToOrdinal(1), string.CardinalToOrdinal(12), string.CardinalToOrdinal(23)", "1st 12th 23rd")]
    [InlineData("string.FromColor(Color(1, 2, 3)), string.ToColor('4 5 6 7')", "1 2 3 255 4 5 6 7")]
    [InlineData("string.Interpolate('{who} has {n}', { who = 'Bob', n = 3 })", "Bob has 3")]
    [InlineData("string.NiceName('my_coolThing')", "My cool Thing")]
    [InlineData("string.JavascriptSafe('a\"b')", "a\\\"b")]
    [InlineData("string.gfind('ab', '.')()", "a")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));
}
