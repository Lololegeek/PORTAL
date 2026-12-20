using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Api;

public sealed class IncludeTests : IDisposable
{
    private readonly TemporaryLuaDirectory _temp = new();
    private readonly string _root;

    public IncludeTests()
    {
        _root = Path.Combine(_temp.FullPath, "lua");
        _temp.Write("lua/shared.lua", "print('root shared')");
        _temp.Write("lua/addon/init.lua", "print(include('shared.lua'))");
        _temp.Write("lua/addon/shared.lua", "return 'addon shared'");
        _temp.Write("lua/broken.lua", "local = 1");
        _temp.Write("lua/loop.lua", "include('loop.lua')");
        _temp.Write("lua/data.txt", "print('not lua')");
        _temp.Write("secret.lua", "print('secret')");
        _temp.Write("lua-other/secret.lua", "print('secret')");
    }

    private LuaExecutionResult Run(string source)
    {
        using var fixture = new GModFixture(new GModEnvironmentOptions
        {
            ModuleResolver = new MountModuleResolver(new DirectoryFileMount(_root, ".lua")),
        });
        return fixture.Run(source);
    }

    [Fact]
    public void Nested_include_prefers_the_requesting_directory()
    {
        Assert.Equal(["addon shared"], Run("include('addon/init.lua')").Output);
        Assert.Equal(["root shared"], Run("include('shared.lua')").Output);
    }

    [Theory]
    [InlineData("../secret.lua")]
    [InlineData("../lua-other/secret.lua")]
    [InlineData("addon/../../secret.lua")]
    [InlineData("data.txt")]
    [InlineData("missing.lua")]
    [InlineData("shared.lua::$DATA")]
    [InlineData("/secret.lua")]
    [InlineData("")]
    public void Files_outside_the_root_or_not_lua_are_not_found(string path)
    {
        var result = Run($"include('{path}')");

        Assert.Empty(result.Output);
        Assert.Contains("file not found", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Absolute_path_is_refused()
    {
        var path = Path.Combine(_root, "shared.lua").Replace('\\', '/');

        Assert.Contains("file not found", Run($"include('{path}')").Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Syntax_error_names_the_included_file()
    {
        var error = Run("include('broken.lua')").Error;

        Assert.Equal(LuaErrorKind.Syntax, error?.Kind);
        Assert.StartsWith("broken.lua:1:", error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Error_without_a_position_names_the_included_file()
    {
        _temp.Write("lua/nil.lua", "local key\nlocal t = { [key] = 1 }");

        _temp.Write("lua/outer.lua", "include('nil.lua')");

        var error = Run("include('outer.lua')").Error;

        Assert.Equal("nil.lua: the table index is nil", error?.Message);
        Assert.Equal("nil.lua", error?.ScriptName);
    }

    [Fact]
    public void Include_loop_is_an_error()
    {
        Assert.Contains("stack overflow", Run("include('loop.lua')").Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Include_without_a_resolver_fails()
    {
        using var fixture = new GModFixture();

        Assert.Contains("file not found", fixture.Run("include('a.lua')").Error?.Message, StringComparison.Ordinal);
    }

    public void Dispose() => _temp.Dispose();
}
