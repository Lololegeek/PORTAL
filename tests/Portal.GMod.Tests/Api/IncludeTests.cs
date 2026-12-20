using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Api;

public sealed class IncludeTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("portal-include-");
    private readonly string _root;

    public IncludeTests()
    {
        _root = Path.Combine(_temp.FullName, "lua");
        Write("lua/shared.lua", "print('root shared')");
        Write("lua/addon/init.lua", "print(include('shared.lua'))");
        Write("lua/addon/shared.lua", "return 'addon shared'");
        Write("lua/broken.lua", "local = 1");
        Write("lua/loop.lua", "include('loop.lua')");
        Write("lua/data.txt", "print('not lua')");
        Write("secret.lua", "print('secret')");
        Write("lua-other/secret.lua", "print('secret')");
    }

    private void Write(string path, string content)
    {
        var file = new FileInfo(Path.Combine(_temp.FullName, path));
        file.Directory!.Create();
        File.WriteAllText(file.FullName, content);
    }

    private LuaExecutionResult Run(string source)
    {
        using var fixture = new GModFixture(new GModEnvironmentOptions
        {
            ModuleResolver = new DirectoryModuleResolver(_root),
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

    public void Dispose() => _temp.Delete(recursive: true);
}
