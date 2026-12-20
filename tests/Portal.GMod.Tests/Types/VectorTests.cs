using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Types;

public sealed class VectorTests
{
    [Theory]
    [InlineData("Vector()", "0.000000 0.000000 0.000000")]
    [InlineData("Vector('1 2 3')", "1.000000 2.000000 3.000000")]
    [InlineData("type(Vector()), TypeID(Vector()), isvector(Vector()), istable(Vector())", "Vector 10 true false")]
    [InlineData("Vector(1, 2, 3).x, Vector(1, 2, 3).Y, Vector(1, 2, 3)[3]", "1 2 3")]
    [InlineData("Vector(1, 2, 3) + Vector(1, 1, 1)", "2.000000 3.000000 4.000000")]
    [InlineData("Vector(1, 2, 3) - Vector(1, 1, 1)", "0.000000 1.000000 2.000000")]
    [InlineData("2 * Vector(1, 2, 3)", "2.000000 4.000000 6.000000")]
    [InlineData("Vector(1, 2, 3) * Vector(2, 3, 4)", "2.000000 6.000000 12.000000")]
    [InlineData("Vector(2, 4, 6) / 2", "1.000000 2.000000 3.000000")]
    [InlineData("-Vector(1, 2, 3)", "-1.000000 -2.000000 -3.000000")]
    [InlineData("Vector(1, 2, 3) == Vector(1, 2, 3), Vector(1, 2, 3) == Vector(1, 2, 4)", "true false")]
    [InlineData("Vector(3, 4, 0):Length(), Vector(3, 4, 0):LengthSqr()", "5 25")]
    [InlineData("Vector(3, 4, 9):Length2D(), Vector(3, 4, 9):Length2DSqr()", "5 25")]
    [InlineData("Vector(1, 0, 0):Distance(Vector(4, 4, 0)), Vector(1, 0, 0):DistToSqr(Vector(4, 4, 0))", "5 25")]
    [InlineData("Vector(1, 0, 8):Distance2D(Vector(4, 4, 0)), Vector(1, 0, 8):Distance2DSqr(Vector(4, 4, 0))", "5 25")]
    [InlineData("Vector(1, 2, 3):Dot(Vector(4, 5, 6)), Vector(1, 2, 3):DotProduct(Vector(4, 5, 6))", "32 32")]
    [InlineData("Vector(1, 0, 0):Cross(Vector(0, 1, 0))", "0.000000 0.000000 1.000000")]
    [InlineData("Vector(0, 0, 5):GetNormalized()", "0.000000 0.000000 1.000000")]
    [InlineData("Vector(0, 5, 0):GetNormal()", "0.000000 1.000000 0.000000")]
    [InlineData("Vector(1, 2, 3):GetNegated()", "-1.000000 -2.000000 -3.000000")]
    [InlineData("Vector():IsZero(), Vector(1, 0, 0):IsZero()", "true false")]
    [InlineData("Vector(1, 1, 1):IsEqualTol(Vector(1.1, 1, 1), 0.2), Vector():IsEqualTol(Vector(1, 0, 0), 0.2)", "true false")]
    [InlineData("Vector(1, 1, 1):WithinAABox(Vector(0, 0, 0), Vector(2, 2, 2))", "true")]
    [InlineData("Vector(3, 1, 1):WithinAABox(Vector(0, 0, 0), Vector(2, 2, 2))", "false")]
    [InlineData("Vector(0, 1, 0):Angle().y, Vector(0, 0, 1):Angle().p", "90 270")]
    [InlineData("Vector(0, 0, 100):AngleEx(Vector())", "-90.000 -0.000 0.000")]
    [InlineData("Vector(1, 2, 3):Unpack()", "1 2 3")]
    [InlineData("table.concat(Vector(1, 2, 3):ToTable(), ',')", "1,2,3")]
    [InlineData("Vector(1, 0, 0.5):ToColor()", "255 0 127 255")]
    [InlineData("LerpVector(0.5, Vector(0, 0, 0), Vector(2, 4, 6))", "1.000000 2.000000 3.000000")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate(expression));

    [Theory]
    [InlineData("v:Add(Vector(1, 1, 1))", "2 3 4")]
    [InlineData("v:Sub(Vector(1, 1, 1))", "0 1 2")]
    [InlineData("v:Mul(2)", "2 4 6")]
    [InlineData("v:Div(2)", "0.5 1 1.5")]
    [InlineData("v:Negate()", "-1 -2 -3")]
    [InlineData("v:Zero()", "0 0 0")]
    [InlineData("v:Set(Vector(7, 8, 9))", "7 8 9")]
    [InlineData("v:SetUnpacked(7, 8, 9)", "7 8 9")]
    [InlineData("v.x = 5 v[2] = 6 v.b = 7", "5 6 7")]
    [InlineData("v = Vector(0, 0, 4) v:Normalize()", "0 0 1")]
    [InlineData("v = Vector(1, 0, 0) v:Rotate(Angle(0, 90, 0)) v.x = 0", "0 1 0")]
    public void Statement_changes_the_vector_in_place(string statement, string expected) =>
        Assert.Equal(
            [expected],
            GModFixture.Output($"local v = Vector(1, 2, 3) {statement} print(v.x .. ' ' .. v.y .. ' ' .. v.z)"));

    [Fact]
    public void Components_have_single_precision() =>
        Assert.Equal("false", GModFixture.Evaluate("Vector(0.1, 0, 0).x == 0.1"));

    [Fact]
    public void Constructor_copies_its_argument() =>
        Assert.Equal(
            ["1 5"],
            GModFixture.Output("local a = Vector(1, 0, 0) local b = Vector(a) b.x = 5 print(a.x .. ' ' .. b.x)"));

    [Fact]
    public void Random_vector_stays_in_range() =>
        Assert.Equal(
            ["true true"],
            GModFixture.Output(
                """
                local low, high = Vector(2, 2, 2), Vector(3, 3, 3)
                local v = Vector() v:Random(2, 3)
                print(tostring(v:WithinAABox(low, high)) .. " " .. tostring(VectorRand(2, 3):WithinAABox(low, high)))
                """));

    [Theory]
    [InlineData("return Vector(1, 2, 3) + 1")]
    [InlineData("Vector(1, 2, 3).speed = 1")]
    [InlineData("return Vector(1, 2, 3):Dot(5)")]
    public void Wrong_use_is_an_error(string source)
    {
        using var fixture = new GModFixture();

        Assert.Equal(LuaErrorKind.Runtime, fixture.Run(source).Error?.Kind);
    }
}
