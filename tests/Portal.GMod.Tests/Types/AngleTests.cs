namespace Portal.GMod.Tests.Types;

public sealed class AngleTests
{
    [Theory]
    [InlineData("Angle()", "0.000 0.000 0.000")]
    [InlineData("Angle('1 2 3')", "1.000 2.000 3.000")]
    [InlineData("type(Angle()), TypeID(Angle()), isangle(Angle())", "Angle 11 true")]
    [InlineData("Angle(1, 2, 3).pitch, Angle(1, 2, 3).y, Angle(1, 2, 3).roll, Angle(1, 2, 3)[1]", "1 2 3 1")]
    [InlineData("Angle(1, 2, 3) + Angle(1, 1, 1)", "2.000 3.000 4.000")]
    [InlineData("Angle(1, 2, 3) - Angle(1, 1, 1)", "0.000 1.000 2.000")]
    [InlineData("Angle(1, 2, 3) * 2", "2.000 4.000 6.000")]
    [InlineData("2 * Angle(1, 2, 3)", "2.000 4.000 6.000")]
    [InlineData("Angle(2, 4, 6) / 2", "1.000 2.000 3.000")]
    [InlineData("-Angle(1, 2, 3)", "-1.000 -2.000 -3.000")]
    [InlineData("Angle(1, 2, 3) == Angle(1, 2, 3)", "true")]
    [InlineData("Angle():IsZero(), Angle(1, 1, 1):IsEqualTol(Angle(1, 1, 2), 0.5)", "true false")]
    [InlineData("Angle():Forward() == Vector(1, 0, 0)", "true")]
    [InlineData("Angle():Right() == Vector(0, -1, 0)", "true")]
    [InlineData("Angle():Up() == Vector(0, 0, 1)", "true")]
    [InlineData("Angle(1, 2, 3):Unpack()", "1 2 3")]
    [InlineData("table.concat(Angle(1, 2, 3):ToTable(), ',')", "1,2,3")]
    [InlineData("LerpAngle(0.5, Angle(0, 350, 0), Angle(0, 10, 0)):Forward():Dot(Vector(1, 0, 0)) > 0.999", "true")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));

    [Theory]
    [InlineData("a:Add(Angle(1, 1, 1))", "2.000 3.000 4.000")]
    [InlineData("a:Sub(Angle(1, 1, 1))", "0.000 1.000 2.000")]
    [InlineData("a:Mul(2)", "2.000 4.000 6.000")]
    [InlineData("a:Div(2)", "0.500 1.000 1.500")]
    [InlineData("a:Zero()", "0.000 0.000 0.000")]
    [InlineData("a:Set(Angle(7, 8, 9))", "7.000 8.000 9.000")]
    [InlineData("a:SetUnpacked(7, 8, 9)", "7.000 8.000 9.000")]
    [InlineData("a:SetUnpacked(190, -190, 360) a:Normalize()", "-170.000 170.000 0.000")]
    [InlineData("a.y = 50 a:SnapTo('y', 45)", "1.000 45.000 3.000")]
    [InlineData("a:Zero() a:RotateAroundAxis(Vector(0, 0, 1), 90) a.p = 0 a.r = 0", "0.000 90.000 0.000")]
    public void Statement_changes_the_angle_in_place(string statement, string expected) =>
        Assert.Equal([expected], GModFixture.Output($"local a = Angle(1, 2, 3) {statement} print(a)"));

    [Fact]
    public void Random_angle_stays_in_range() =>
        Assert.Equal(
            ["true true"],
            GModFixture.Output(
                """
                local function inRange(angle) return angle.p >= 2 && angle.p <= 3 && angle.r >= 2 && angle.r <= 3 end
                local a = Angle() a:Random(2, 3)
                print(tostring(inRange(a)) .. " " .. tostring(inRange(AngleRand(2, 3))))
                """));

    [Fact]
    public void Snapping_an_unknown_component_is_reported()
    {
        using var fixture = new GModFixture();

        Assert.Single(fixture.Run("Angle():SnapTo('speed', 45)").NonFatalErrors);
    }
}
