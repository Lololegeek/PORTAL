namespace Portal.GMod.Tests.Networking;

public sealed class MessageValueTests
{
    [Theory]
    [InlineData("net.WriteBit(true) net.WriteBit(false)", "net.ReadBit(), net.ReadBit()", "1\t0")]
    [InlineData("net.WriteBool(true) net.WriteBool(nil)", "net.ReadBool(), net.ReadBool()", "true\tfalse")]
    [InlineData("net.WriteUInt(5, 3) net.WriteUInt(4294967295, 32)", "net.ReadUInt(3), net.ReadUInt(32)", "5\t4294967295")]
    [InlineData("net.WriteUInt(9, 3) net.WriteUInt(5.9, 8)", "net.ReadUInt(3), net.ReadUInt(8)", "1\t5")]
    [InlineData("net.WriteInt(-4, 3) net.WriteInt(3, 3)", "net.ReadInt(3), net.ReadInt(3)", "-4\t3")]
    [InlineData("net.WriteInt(-2147483648, 32) net.WriteInt(-1, 1)", "net.ReadInt(32), net.ReadInt(1)", "-2147483648\t-1")]
    [InlineData("net.WriteUInt64('18446744073709551615')", "net.ReadUInt64()", "18446744073709551615")]
    [InlineData("net.WriteUInt64('99999999999999999999') net.WriteUInt64(12) net.WriteUInt64('x')",
        "net.ReadUInt64(), net.ReadUInt64(), net.ReadUInt64()", "18446744073709551615\t12\t0")]
    [InlineData("net.WriteFloat(0.5) net.WriteFloat(0.1)", "net.ReadFloat(), net.ReadFloat() == 0.1", "0.5\tfalse")]
    [InlineData("net.WriteDouble(0.1) net.WriteDouble(-math.huge)", "net.ReadDouble() == 0.1, net.ReadDouble()", "true\t-inf")]
    [InlineData("net.WriteString('a\\0b') net.WriteString('é')", "net.ReadString(), net.ReadString()", "a\té")]
    [InlineData("net.WriteData('a\\0b') net.WriteData('abc', 2)", "#net.ReadData(3), net.ReadData(2)", "3\tab")]
    [InlineData("net.WriteVector(Vector(1.5, -2, 0))", "net.ReadVector()", "1.500000 -2.000000 0.000000")]
    [InlineData("net.WriteVector(Vector(0.1, -0.1, 16384))", "net.ReadVector()", "0.093750 -0.093750 16384.000000")]
    [InlineData("net.WriteVector(Vector(16385, 0, 0))", "net.ReadVector()", "1.000000 0.000000 0.000000")]
    [InlineData("net.WriteAngle(Angle(-45, 90, 0.5))", "net.ReadAngle()", "-45.000 90.000 0.500")]
    [InlineData("net.WriteNormal(Vector(0, 0, -1)) net.WriteNormal(Vector(-1, 0, 0))",
        "net.ReadNormal(), net.ReadNormal()", "0.000000 0.000000 -1.000000\t-1.000000 0.000000 0.000000")]
    [InlineData("net.WriteColor(Color(1, 2, 3, 4)) net.WriteColor(Color(1, 2, 3, 4), false)",
        "net.ReadColor(), net.ReadColor(false)", "1 2 3 4\t1 2 3 255")]
    [InlineData("net.WriteEntity(Player(1)) net.WriteEntity(NULL)",
        "net.ReadEntity(), IsValid(net.ReadEntity())", "Player [1][Al]\tfalse")]
    [InlineData("net.WritePlayer(Player(1)) net.WritePlayer(nil)",
        "net.ReadPlayer() == LocalPlayer(), IsValid(net.ReadPlayer())", "true\tfalse")]
    public void Values_survive_the_transfer(string write, string read, string expected)
    {
        using var fixture = new NetworkFixture();

        Assert.Equal([expected, "0\t0"], fixture.Transfer(write, $"print({read}) print(net.BytesLeft())"));
    }

    [Fact]
    public void Tables_keep_their_types()
    {
        using var fixture = new NetworkFixture();

        var output = fixture.Transfer(
            """
            local shared = { 1 }
            net.WriteTable({ a = "x", [2] = true, n = { 5.5 }, v = Vector(1, 2, 3), c = Color(1, 2, 3), p = Player(1), s = shared, t = shared })
            net.WriteTable({ "a", "b" }, true)
            """,
            """
            local t, list = net.ReadTable(), net.ReadTable(true)
            print(t.a, t[2], t.n[1], t.v, IsColor(t.c), t.p, t.s[1], t.t[1], table.Count(t))
            print(table.concat(list, " "), #list)
            """);

        Assert.Equal(["x\ttrue\t5.5\t1.000000 2.000000 3.000000\ttrue\tPlayer [1][Al]\t1\t1\t8", "a b\t2"], output);
    }

    [Fact]
    public void Reading_too_much_gives_the_documented_defaults()
    {
        using var fixture = new NetworkFixture();

        var output = fixture.Transfer(
            "net.WriteUInt(7, 4)",
            """
            print(net.ReadUInt(8), net.BytesLeft())
            print(net.ReadUInt(4), net.ReadInt(4), net.ReadBit(), net.ReadBool(), net.ReadFloat(), net.ReadDouble())
            print(net.ReadString() == "", net.ReadData(5) == "\0", net.ReadUInt64(), net.ReadVector(), net.ReadNormal())
            """);

        Assert.Equal(
            [
                "0\t0\t0",
                "0\t0\t0\tfalse\t0\t0",
                "true\ttrue\t0\t0.000000 0.000000 0.000000\t0.000000 0.000000 1.000000",
            ],
            output);
    }

    [Fact]
    public void Damaged_table_stops_at_the_end_of_the_message()
    {
        using var fixture = new NetworkFixture();

        Assert.Equal(["0"], fixture.Transfer("net.WriteUInt(4294967295, 32)", "print(#net.ReadTable(true))"));
    }

    [Theory]
    [InlineData("net.WriteUInt(1, 0)", "number from 1 to 32 expected")]
    [InlineData("net.WriteInt(1, 33)", "number from 1 to 32 expected")]
    [InlineData("net.WriteUInt(1)", "number expected, got no value")]
    [InlineData("net.WriteString({})", "string expected")]
    [InlineData("net.WriteColor('red')", "Color expected")]
    [InlineData("net.WriteType(print)", "cannot write a function")]
    [InlineData("local t = {} t.t = { t } net.WriteTable(t)", "cannot contain itself")]
    public void Wrong_values_are_errors(string source, string message)
    {
        using var fixture = new GModFixture();

        var error = fixture.Run($"util.AddNetworkString('a') net.Start('a') {source}").Error;

        Assert.Contains(message, error?.Message, StringComparison.Ordinal);
    }
}
