namespace Portal.GMod.Tests.Utilities;

public sealed class TypeFunctionTests
{
    [Theory]
    [InlineData("istable({}), istable(1)", "true false")]
    [InlineData("isstring('a'), isstring(1)", "true false")]
    [InlineData("isnumber(1), isnumber('1')", "true false")]
    [InlineData("isbool(false), isbool(nil)", "true false")]
    [InlineData("isfunction(print), isfunction({})", "true false")]
    [InlineData("isentity({}), IsEntity(1), ispanel({}), ismatrix({})", "false false false false")]
    [InlineData("IsColor(Color(1, 2, 3)), IsColor({})", "true false")]
    [InlineData("type(nil), type(1), type('a'), type({}), type(print), type(true)", "nil number string table function boolean")]
    [InlineData("TypeID(nil), TypeID(true), TypeID(1), TypeID('a'), TypeID({}), TypeID(print)", "0 1 3 4 5 6")]
    [InlineData("TypeID(Color(1, 2, 3)), TYPE_COLOR", "5 255")]
    [InlineData("tobool(0), tobool('0'), tobool('false'), tobool(''), tobool(nil)", "false false false true false")]
    [InlineData("tobool(1), tobool('true'), tobool({})", "true true true")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));
}
