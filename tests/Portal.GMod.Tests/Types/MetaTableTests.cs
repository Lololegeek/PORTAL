using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Types;

public sealed class MetaTableTests
{
    [Fact]
    public void Scripts_can_add_methods_to_a_type() =>
        Assert.Equal(
            ["6"],
            GModFixture.Output(
                """
                local meta = FindMetaTable("Vector")
                function meta:Sum() return self.x + self.y + self.z end
                print(Vector(1, 2, 3):Sum())
                """));

    [Fact]
    public void Registered_metatable_is_found_by_name() =>
        Assert.Equal(
            ["true Car"],
            GModFixture.Output(
                """
                local car = {}
                RegisterMetaTable("Car", car)
                print(tostring(FindMetaTable("Car") == car) .. " " .. car.MetaName)
                """));

    [Fact]
    public void Unknown_metatable_is_nil() => Assert.Equal("nil", GModFixture.Evaluate("FindMetaTable('Nothing')"));

    [Fact]
    public void Types_do_not_leak_between_runtimes()
    {
        using var first = new GModFixture();
        first.Run("FindMetaTable('Vector').Leaked = true").ThrowIfFailed();

        Assert.Equal("nil", GModFixture.Evaluate("FindMetaTable('Vector').Leaked"));
    }

    [Fact]
    public void Method_that_needs_the_engine_is_an_unsupported_api()
    {
        using var fixture = new GModFixture();

        Assert.Equal(LuaErrorKind.UnsupportedApi, fixture.Run("Vector():ToScreen()").Error?.Kind);
    }
}
