using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Files;

public sealed class FileHandleTests : IDisposable
{
    private readonly FileFixture _fixture = new(onDisk: false);

    private string Reopen(string write, string print) => _fixture.Print(
        $"""
        local f = file.Open("a.dat", "wb", "DATA")
        {write}
        f:Close()
        f = file.Open("a.dat", "rb", "DATA")
        print({print})
        f:Close()
        """);

    [Theory]
    [InlineData("f:WriteByte(200) f:WriteByte(-1)", "f:ReadByte(), f:ReadByte(), f:ReadByte()", "200 255 nil")]
    [InlineData("f:WriteBool(true) f:WriteBool(false)", "f:ReadBool(), f:ReadBool(), f:ReadBool()", "true false nil")]
    [InlineData("f:WriteShort(-2) f:WriteUShort(65535)", "f:ReadShort(), f:ReadUShort()", "-2 65535")]
    [InlineData("f:WriteLong(-2) f:WriteULong(4294967295)", "f:ReadLong(), f:ReadULong()", "-2 4294967295")]
    [InlineData("f:WriteFloat(math.pi) f:WriteFloat(66.99)", "f:Seek(4) or f:ReadFloat()", "66.98999786377")]
    [InlineData("f:WriteDouble(0.1)", "f:ReadDouble() == 0.1", "true")]
    [InlineData("f:WriteUInt64('76561198000000001')", "f:ReadUInt64()", "76561198000000001")]
    [InlineData("f:WriteLong(0x01020304)", "f:Read(4) == '\\4\\3\\2\\1'", "true")]
    [InlineData("f:WriteByte(1)", "f:ReadShort(), f:Tell()", "nil 1")]
    public void Binary_values_survive_a_round_trip(string write, string print, string expected) =>
        Assert.Equal(expected, Reopen(write, print));

    [Theory]
    [InlineData("f:Size(), f:Tell(), f:EndOfFile()", "6 0 false")]
    [InlineData("f:Read(), f:EndOfFile(), f:Read()", "abcdef true nil")]
    [InlineData("f:Read(2), f:Read(100)", "ab cdef")]
    [InlineData("f:Skip(2), f:Read(1), f:Skip(-2), f:Read(1)", "2 c -2 b")]
    [InlineData("f:Seek(100) or f:Tell(), f:Seek(-5) or f:Tell()", "6 0")]
    public void Position_can_move(string print, string expected) =>
        Assert.Equal(expected, Reopen("f:Write('abcdef')", print));

    // The expected position comes from the example of File:ReadLine on the wiki.
    [Fact]
    public void Lines_include_their_line_feed() => Assert.Equal(
        "true true 45 last nil",
        Reopen(
            """f:Write("//\n// Default mapcycle file for Garry's Mod.\nlast")""",
            """
            f:ReadLine() == "//\n", f:ReadLine() == "// Default mapcycle file for Garry's Mod.\n", f:Tell(),
            f:ReadLine(), f:ReadLine()
            """));

    [Fact]
    public void Null_character_ends_a_line() => Assert.Equal(
        "true b",
        Reopen("f:Write('a\\0b')", "f:ReadLine() == 'a\\n', f:ReadLine()"));

    [Fact]
    public void Long_lines_are_cut() => Assert.Equal(
        "8192 8",
        Reopen("f:Write(string.rep('x', 8200))", "#f:ReadLine(), #f:ReadLine()"));

    [Fact]
    public void Writing_can_go_back() => Assert.Equal(
        "Xbcdef",
        Reopen("f:Write('abcdef') f:Seek(0) f:Write('X')", "f:Read()"));

    [Fact]
    public void Appending_always_writes_at_the_end() => Assert.Equal(
        "3 5 12345",
        _fixture.Print(
            """
            file.Write("a.txt", "123")
            local f = file.Open("a.txt", "ab", "DATA")
            local start = f:Tell()
            f:Seek(0)
            f:Write("4")
            f:Flush()
            f:Write("5")
            local size = f:Size()
            f:Close()
            print(start, size, file.Read("a.txt"))
            """));

    [Fact]
    public void Opening_for_writing_empties_the_file_at_once() => Assert.Equal(
        "0",
        _fixture.Print("file.Write('a.txt', 'x') file.Open('a.txt', 'w', 'DATA') print(file.Size('a.txt', 'DATA'))"));

    [Theory]
    [InlineData("missing.txt")]
    [InlineData("server.cfg")]
    [InlineData("sv.db")]
    public void Files_that_cannot_be_opened_give_nil(string name) =>
        Assert.Equal("nil", _fixture.Print($"print(file.Open('{name}', 'rb', 'GAME'))"));

    [Fact]
    public void Handle_has_the_file_type() => Assert.Equal(
        "File 34 File [a.txt] true",
        _fixture.Print(
            """
            local f = file.Open("a.txt", "wb", "DATA")
            print(type(f), TypeID(f), tostring(f), FindMetaTable("File").Write == f.Write)
            """));

    [Theory]
    [InlineData("f:Close() f:Write('x')", "file 'a.txt' is closed")]
    [InlineData("f:Close() f = file.Open('a.txt', 'r', 'DATA') f:Write('x')", "is not open for writing")]
    [InlineData("file.Open('a.txt', 'r+', 'DATA')", "file mode 'r+' is not supported")]
    [InlineData("f:WriteUInt64('-1')", "unsigned 64-bit integer expected")]
    [InlineData("f:Read(-1)", "bad argument #2 to 'Read'")]
    [InlineData("f.Write('x', 'y')", "bad argument #1 to 'Write' (File expected, got string)")]
    public void Misuse_is_an_error(string script, string message)
    {
        var error = _fixture.Run("local f = file.Open('a.txt', 'wb', 'DATA') " + script).Error;

        Assert.Contains(message, error!.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Lost_changes_are_reported()
    {
        using var fixture = new FileFixture(onDisk: false, capacity: 5000);

        var result = fixture.Run(
            "local f = file.Open('a.txt', 'wb', 'DATA') f:Write(string.rep('x', 6000)) f:Close()");

        Assert.Equal(LuaExecutionStatus.Completed, result.Status);
        Assert.Contains(
            "couldn't write file 'a.txt'",
            Assert.Single(result.NonFatalErrors).Message,
            StringComparison.Ordinal);
    }

    public void Dispose() => _fixture.Dispose();
}
