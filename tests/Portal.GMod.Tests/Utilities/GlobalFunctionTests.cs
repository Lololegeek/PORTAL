namespace Portal.GMod.Tests.Utilities;

public sealed class GlobalFunctionTests
{
    [Theory]
    [InlineData("Either(true, 1, 2), Either(false, 1, 2)", "1 2")]
    [InlineData("Lerp(0.5, 10, 20), Lerp(-1, 10, 20), Lerp(2, 10, 20)", "15 10 20")]
    [InlineData("TimedSin(1, 0, 10, 0), TimedCos(1, 0, 10, 0)", "0 5")]
    [InlineData("IsTableOfEntitiesValid(nil), IsTableOfEntitiesValid({}), IsTableOfEntitiesValid({ {} })", "false true false")]
    [InlineData("STNDRD(1), STNDRD(2), STNDRD(3), STNDRD(11), STNDRD(24)", "st nd rd th th")]
    [InlineData("Format('%d-%s', 3.7, Vector(1, 2, 3))", "3-1.000000 2.000000 3.000000")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));

    [Theory]
    [InlineData("FORCE_STRING", "5", "5 string")]
    [InlineData("FORCE_NUMBER", "'5'", "5 number")]
    [InlineData("FORCE_BOOL", "'false'", "false boolean")]
    [InlineData("FORCE_ANGLE", "'1 2 3'", "1.000 2.000 3.000 Angle")]
    [InlineData("FORCE_COLOR", "'1 2 3'", "1 2 3 255 table")]
    [InlineData("FORCE_VECTOR", "'1 2 3'", "1.000000 2.000000 3.000000 Vector")]
    [InlineData("nil", "5", "5 number")]
    public void AccessorFunc_converts_the_value(string force, string value, string expected) =>
        Assert.Equal([expected], GModFixture.Output(
            $"local t = {{}} AccessorFunc(t, 'm_Value', 'Value', {force}) t:SetValue({value}) " +
            "print(tostring(t:GetValue()) .. ' ' .. type(t.m_Value))"));
}
