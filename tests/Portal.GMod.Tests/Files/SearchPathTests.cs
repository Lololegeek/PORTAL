using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Files;

public sealed class SearchPathTests : IDisposable
{
    private readonly FileFixture _fixture = new(onDisk: false);

    public SearchPathTests()
    {
        _fixture.AddLua("autorun/b.lua", "print('b')");
        _fixture.AddLua("autorun/a.lua", "print('a')");
        _fixture.AddLua("autorun/client/c.lua", "");
        _fixture.AddLua("autorun/password.txt", "secret");
    }

    [Theory]
    [InlineData("file.Read('autorun/a.lua', 'LUA')", "print('a')")]
    [InlineData("file.Read('lua/autorun/a.lua', 'GAME')", "print('a')")]
    [InlineData("file.Read('lua/autorun/a.lua', true)", "print('a')")]
    [InlineData("file.Exists('autorun\\\\a.lua', 'LUA')", "true")]
    [InlineData("file.Exists('data', 'GAME'), file.IsDir('lua', 'GAME')", "true true")]
    [InlineData("file.Exists('../lua/autorun/a.lua', 'LUA')", "false")]
    [InlineData("file.Size('autorun/a.lua', 'LUA'), file.Size('missing.lua', 'LUA')", "10 -1")]
    [InlineData("file.Time('missing.lua', 'LUA')", "0")]
    [InlineData("os.time() - file.Time('autorun/a.lua', 'LUA') < 60", "true")]
    [InlineData("file.Read('missing.lua', 'LUA'), file.Read('autorun', 'LUA')", "nil nil")]
    [InlineData("file.Open('autorun/a.lua', 'wb', 'LUA')", "nil")]
    public void Lua_files_can_be_read(string expressions, string expected) =>
        Assert.Equal(expected, _fixture.Print($"print({expressions})"));

    [Fact]
    public void Other_files_of_the_lua_directory_are_hidden() => Assert.Equal(
        "nil false -1 2",
        _fixture.Print(
            """
            print(file.Read("autorun/password.txt", "LUA"), file.Exists("autorun/password.txt", "LUA"),
                file.Size("autorun/password.txt", "LUA"), #file.Find("autorun/*", "LUA"))
            """));

    [Fact]
    public void Game_path_shows_the_data_directory() => Assert.Equal(
        "x",
        _fixture.Print("file.Write('a.txt', 'x') print(file.Read('data/a.txt', 'GAME'))"));

    [Theory]
    [InlineData("'autorun/*', 'LUA'", "a.lua,b.lua|client")]
    [InlineData("'autorun/*', 'LUA', 'namedesc'", "b.lua,a.lua|client")]
    [InlineData("'autorun/*.lua', 'LUA'", "a.lua,b.lua|")]
    [InlineData("'autorun/*.*', 'LUA'", "a.lua,b.lua|client")]
    [InlineData("'autorun/B*', 'LUA'", "b.lua|")]
    [InlineData("'*', 'GAME'", "|data,lua")]
    [InlineData("'missing/*', 'LUA'", "|")]
    [InlineData("'../*', 'LUA'", "|")]
    public void Find_lists_files_then_directories(string arguments, string expected) => Assert.Equal(
        expected,
        _fixture.Print(
            $"""
            local files, directories = file.Find({arguments})
            print(table.concat(files, ",") .. "|" .. table.concat(directories, ","))
            """));

    [Fact]
    public void Find_returns_nil_for_an_unknown_search_path() => Assert.Equal(
        "nil nil",
        _fixture.Print("print(file.Find('*', 'Some Addon'))"));

    [Fact]
    public void Search_path_portal_cannot_serve_is_a_compatibility_error()
    {
        var error = _fixture.Run("file.Exists('x', 'WORKSHOP')").Error;

        Assert.Equal(LuaErrorKind.UnsupportedApi, error!.Kind);
        Assert.Contains("WORKSHOP", error.Message, StringComparison.Ordinal);
    }

    public void Dispose() => _fixture.Dispose();
}
