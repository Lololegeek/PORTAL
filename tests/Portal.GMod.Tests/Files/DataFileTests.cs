namespace Portal.GMod.Tests.Files;

/// <summary>Both kinds of data directory must behave the same.</summary>
public sealed class DataFileTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Files_can_be_written_appended_and_read(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("true true This is the content!Append!", fixture.Print(
            """
            local written = file.Write("helloworld.txt", "This is the content!")
            local appended = file.Append("helloworld.txt", "Append!")
            print(written, appended, file.Read("helloworld.txt", "DATA"))
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Writing_replaces_the_contents_and_keeps_every_byte(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("true 256 true", fixture.Print(
            """
            local bytes = {}
            for i = 0, 255 do bytes[#bytes + 1] = string.char(i) end
            bytes = table.concat(bytes)
            file.Write("a.dat", string.rep("long", 500))
            file.Write("a.dat", bytes)
            print(file.Read("a.dat") == bytes, file.Size("a.dat", "DATA"), file.Read("a.dat", false) == bytes)
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Directories_must_exist_before_their_files(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("false true true false true", fixture.Print(
            """
            local early = file.Write("a/b/c.txt", "x")
            file.CreateDir("a/b")
            file.CreateDir("a/b")
            print(early, file.Write("a/b/c.txt", "x"), file.IsDir("a/b", "DATA"), file.IsDir("a/b/c.txt", "DATA"),
                file.Exists("a/b/c.txt", "DATA"))
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Only_files_and_empty_directories_can_be_deleted(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("false true true false false", fixture.Print(
            """
            file.CreateDir("a")
            file.Write("a/b.txt", "x")
            print(file.Delete("a"), file.Delete("a/b.txt"), file.Delete("a"), file.Delete("a"), file.Exists("a", "DATA"))
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Files_and_directories_can_be_renamed(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("true true false false false false x", fixture.Print(
            """
            file.CreateDir("a")
            file.Write("a/b.txt", "x")
            file.Write("other.txt", "y")
            print(file.Rename("a/b.txt", "a/c.txt"), file.Rename("a", "d"),
                file.Rename("missing.txt", "e.txt"), file.Rename("d/c.txt", "other.txt"),
                file.Rename("d/c.txt", "d/c.lua"), file.Rename("d", "d/e"), file.Read("d/c.txt"))
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Names_are_forced_to_lower_case(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk);

        Assert.Equal("true x", fixture.Print("print(file.Write('MyFile.TXT', 'x'), file.Read('myfile.txt'))"));
        Assert.Equal("myfile.txt", fixture.Print("print(unpack((file.Find('*', 'DATA'))))"));
    }

    [Theory]
    [InlineData("script.lua")]
    [InlineData("program.exe")]
    [InlineData("noextension")]
    [InlineData("../outside.txt")]
    [InlineData("a/../../outside.txt")]
    [InlineData("a.txt:stream.txt")]
    [InlineData("C:/outside.txt")]
    [InlineData("two  spaces.txt")]
    [InlineData("quote\\\".txt")]
    [InlineData("what?.txt")]
    [InlineData("con.txt")]
    [InlineData("a/nul.json")]
    [InlineData("dot./a.txt")]
    [InlineData("é.txt")]
    [InlineData("")]
    public void Dangerous_names_are_refused(string name)
    {
        using var fixture = new FileFixture(onDisk: true);

        Assert.Equal("false false nil", fixture.Print(
            $"""
            file.CreateDir("a")
            print(file.Write("{name}", "x"), file.Append("{name}", "x"), file.Open("{name}", "wb", "DATA"))
            """));
        Assert.Single(Directory.GetFileSystemEntries(fixture.DataPath));
        Assert.Single(Directory.GetFileSystemEntries(Path.GetDirectoryName(fixture.DataPath)!));
    }

    [Fact]
    public void Links_are_neither_followed_nor_listed()
    {
        using var fixture = new FileFixture(onDisk: true);
        using var outside = new TemporaryLuaDirectory();
        outside.Write("secret.txt", "secret");
        if (!TryCreateLink(Path.Combine(fixture.DataPath, "link"), outside.FullPath))
        {
            Assert.Skip("This account cannot create links.");
        }

        Assert.Equal("nil false false 0", fixture.Print(
            """
            local _, directories = file.Find("*", "DATA")
            print(file.Read("link/secret.txt"), file.Write("link/new.txt", "x"), file.Exists("link", "DATA"),
                #directories)
            """));
        Assert.Single(Directory.GetFiles(outside.FullPath));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Storage_is_limited_and_freed_by_deletion(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk, capacity: 10_000);

        Assert.Equal("true false false true true", fixture.Print(
            """
            local first = file.Write("a.txt", string.rep("x", 5000))
            local second = file.Write("b.txt", string.rep("x", 5000))
            local appended = file.Append("a.txt", string.rep("x", 5000))
            print(first, second, appended, file.Delete("a.txt"), file.Write("b.txt", string.rep("x", 5000)))
            """));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Empty_entries_count_towards_the_limit(bool onDisk)
    {
        using var fixture = new FileFixture(onDisk, capacity: 10_000);

        Assert.Equal("2", fixture.Print(
            """
            for i = 1, 50 do file.CreateDir("d" .. i) end
            local _, directories = file.Find("*", "DATA")
            print(#directories)
            """));
    }

    private static bool TryCreateLink(string path, string target)
    {
        try
        {
            Directory.CreateSymbolicLink(path, target);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
