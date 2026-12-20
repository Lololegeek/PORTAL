namespace Portal.GMod.Tests.Utilities;

public sealed class ColorFunctionTests
{
    [Theory]
    [InlineData("tostring(Color(1, 2, 3)), tostring(Color(1, 2, 3, 4)), tostring(Color(300, 0, 0))", "1 2 3 255 1 2 3 4 255 0 0 255")]
    [InlineData("tostring(HexToColor('#ff8000')), tostring(HexToColor('#f80')), tostring(HexToColor('#01020304'))", "255 128 0 255 255 136 0 255 1 2 3 4")]
    [InlineData("Color(1, 2, 3) == Color(1, 2, 3), Color(1, 2, 3) == Color(1, 2, 4)", "true false")]
    [InlineData("Color(255, 128, 0):ToHex(), Color(1, 2, 3, 4):ToHex()", "#ff8000 #01020304")]
    [InlineData("Color(1, 2, 3):Unpack()", "1 2 3 255")]
    [InlineData("table.concat(Color(1, 2, 3):ToTable(), ',')", "1,2,3,255")]
    [InlineData("Color(255, 0, 0):ToVector()", "1.000000 0.000000 0.000000")]
    [InlineData("tostring(Color(0, 0, 0):Lerp(Color(100, 200, 50), 0.5))", "50 100 25 255")]
    [InlineData("tostring(ColorAlpha(Color(1, 2, 3), 9)), ColorRand().a, IsColor(ColorRand(true))", "1 2 3 9 255 true")]
    [InlineData("HSVToColor(120, 1, 1).g, HSLToColor(240, 1, 0.5).b, HWBToColor(0, 0, 0).r", "255 255 255")]
    [InlineData("ColorToHSV(Color(0, 255, 0))", "120 1 1")]
    [InlineData("ColorToHSL(Color(0, 0, 255))", "240 1 0.5")]
    [InlineData("Color(0, 255, 0):ToHSV()", "120 1 1")]
    [InlineData("Color(0, 0, 255):ToHSL()", "240 1 0.5")]
    [InlineData("Color(0, 255, 0):ToHWB()", "120 0 0")]
    [InlineData("Color(0, 255, 0):GetHue(), Color(0, 255, 0):GetSaturation(), Color(0, 255, 0):GetBrightness()", "120 1 1")]
    [InlineData("Color(0, 255, 0):GetLightness(), Color(0, 255, 0):GetWhiteness(), Color(0, 255, 0):GetBlackness()", "0.5 0 0")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));

    [Theory]
    [InlineData("c:SetUnpacked(1, 2, 3, 4)", "1 2 3 4")]
    [InlineData("c:SetHue(120)", "0 255 0 255")]
    [InlineData("c:AddHue(120)", "0 255 0 255")]
    [InlineData("c:SetSaturation(0)", "255 255 255 255")]
    [InlineData("c:AddSaturation(-1)", "255 255 255 255")]
    [InlineData("c:SetBrightness(0)", "0 0 0 255")]
    [InlineData("c:AddBrightness(-1)", "0 0 0 255")]
    [InlineData("c:SetLightness(1)", "255 255 255 255")]
    [InlineData("c:AddLightness(0.5)", "255 255 255 255")]
    [InlineData("c:SetWhiteness(1)", "255 255 255 255")]
    [InlineData("c:AddWhiteness(1)", "255 255 255 255")]
    [InlineData("c:SetBlackness(1)", "0 0 0 255")]
    [InlineData("c:AddBlackness(1)", "0 0 0 255")]
    [InlineData("local copy = c:Copy() copy.r = 5", "255 0 0 255")]
    public void Statement_changes_the_color_in_place(string statement, string expected) =>
        Assert.Equal([expected], GModFixture.Output($"local c = Color(255, 0, 0) {statement} print(c)"));
}
