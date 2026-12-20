namespace Portal.GMod.Tests.Utilities;

public sealed class MathFunctionTests
{
    private static readonly string[] _shapes =
        ["Sine", "Quad", "Cubic", "Quart", "Quint", "Expo", "Circ", "Back", "Elastic", "Bounce"];

    public static TheoryData<string> Curves =>
    [
        .. _shapes.Select(shape => "In" + shape),
        .. _shapes.Select(shape => "Out" + shape),
        .. _shapes.Select(shape => "InOut" + shape),
    ];

    [Theory]
    [InlineData("math.Clamp(5, 1, 3), math.Clamp(0, 1, 3), math.Clamp(2, 1, 3)", "3 1 2")]
    [InlineData("math.Round(2.5), math.Round(-2.5), math.Round(1.256, 2), math.Round(149, -1)", "3 -2 1.26 150")]
    [InlineData("math.Truncate(1.29, 1), math.Truncate(-1.29, 1)", "1.2 -1.2")]
    [InlineData("math.Sign(-3), math.Sign(0), math.Sign(3)", "-1 0 1")]
    [InlineData("math.Approach(1, 5, 2), math.Approach(4, 5, 2), math.Approach(5, 1, 2)", "3 5 3")]
    [InlineData("math.NormalizeAngle(190), math.NormalizeAngle(-190)", "-170 170")]
    [InlineData("math.AngleDifference(350, 10), math.ApproachAngle(350, 10, 5)", "-20 355")]
    [InlineData("math.Remap(5, 0, 10, 0, 100), math.TimeFraction(0, 10, 5), math.SnapTo(47, 45)", "50 0.5 45")]
    [InlineData("math.Distance(0, 0, 3, 4), math.Dist(0, 0, 3, 4), math.DistanceSqr(0, 0, 3, 4)", "5 5 25")]
    [InlineData("math.IntToBin(5), math.BinToInt('101')", "101 5")]
    [InlineData("math.Factorial(5), math.IsNearlyEqual(1, 1 + 1e-10), math.IsNearlyEqual(1, 2)", "120 true false")]
    [InlineData("math.Min(2, 1), math.Max(2, 1), math.mod(7, 4)", "1 2 3")]
    [InlineData("math.QuadraticBezier(0.5, 0, 10, 0), math.CubicBezier(0.5, 0, 10, 10, 0)", "5 7.5")]
    [InlineData("math.CHSpline(0, 0, 1, 2, 3), math.CHSpline(1, 0, 1, 2, 3), math.calcBSplineN(3, 1, 0.5, 1)", "0 2 1")]
    [InlineData("math.EaseInOut(0, 0.5, 0.5), math.EaseInOut(1, 0.5, 0.5)", "0 1")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));

    [Theory]
    [MemberData(nameof(Curves))]
    public void Ease_curve_goes_from_zero_to_one(string name) =>
        Assert.Equal(
            "0 1",
            GModFixture.Evaluate($"math.abs(math.Round(math.ease.{name}(0), 6)), math.Round(math.ease.{name}(1), 6)"));

    [Theory]
    [InlineData("InQuad", "0.0625")]
    [InlineData("OutQuad", "0.4375")]
    [InlineData("InOutQuad", "0.125")]
    [InlineData("InCubic", "0.015625")]
    [InlineData("InOutQuart", "0.03125")]
    public void Ease_curve_has_the_expected_shape(string name, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate($"math.ease.{name}(0.25)"));

    [Fact]
    public void Spline_point_is_a_vector() =>
        Assert.Equal("Vector", GModFixture.Evaluate(
            "type(math.BSplinePoint(0.5, { Vector(), Vector(1, 1, 1), Vector(2, 2, 2), Vector(3, 3, 3) }, 1))"));

    [Fact]
    public void Random_number_stays_in_range() =>
        Assert.Equal("true", GModFixture.Evaluate("math.Rand(2, 3) >= 2 && math.Rand(2, 3) <= 3"));
}
