using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Api;

public sealed class RealmTests : IDisposable
{
    private readonly TemporaryLuaDirectory _directory = new();

    public RealmTests()
    {
        _directory.Write("addon/init.lua", "AddCSLuaFile('cl_init.lua') AddCSLuaFile('shared.lua') include('shared.lua')");
        _directory.Write("addon/cl_init.lua", "include('shared.lua')");
        _directory.Write("addon/shared.lua", "AddCSLuaFile() print(SERVER and 'server' or 'client')");
        _directory.Write("empty.lua", "");
    }

    private GModFixture Create(ScriptRealm realm) => new(new GModEnvironmentOptions
    {
        Realm = realm,
        ModuleResolver = new MountModuleResolver(new DirectoryFileMount(_directory.FullPath, ".lua")),
    });

    [Theory]
    [InlineData(ScriptRealm.Server, "true\tfalse\ttrue\tnil")]
    [InlineData(ScriptRealm.Client, "false\ttrue\tnil\ttrue")]
    public void Globals_describe_the_realm(ScriptRealm realm, string expected)
    {
        using var fixture = Create(realm);

        Assert.Equal([expected], fixture.Run("print(SERVER, CLIENT, GAME_DLL, CLIENT_DLL)").Output);
    }

    [Fact]
    public void Server_is_the_default_realm() => Assert.Equal("true", GModFixture.Evaluate("SERVER"));

    [Fact]
    public void Server_lists_each_client_file_once_with_its_resolved_path()
    {
        using var fixture = Create(ScriptRealm.Server);

        var result = fixture.Run("include('addon/init.lua')").ThrowIfFailed();

        Assert.Equal(["server"], result.Output);
        Assert.Equal(["addon/cl_init.lua", "addon/shared.lua"], fixture.Environment.ClientFiles);
    }

    [Fact]
    public void Call_without_a_path_adds_the_running_script()
    {
        using var fixture = Create(ScriptRealm.Server);

        fixture.Run("AddCSLuaFile()").ThrowIfFailed();

        Assert.Equal(["test.lua"], fixture.Environment.ClientFiles);
    }

    [Fact]
    public void Client_ignores_the_call()
    {
        using var fixture = Create(ScriptRealm.Client);

        var result = fixture.Run("AddCSLuaFile('missing.lua') include('addon/cl_init.lua')").ThrowIfFailed();

        Assert.Equal(["client"], result.Output);
        Assert.Empty(result.NonFatalErrors);
        Assert.Empty(fixture.Environment.ClientFiles);
    }

    [Theory]
    [InlineData("missing.lua", "file not found")]
    [InlineData("../secret.lua", "file not found")]
    [InlineData("empty.lua", "file is empty")]
    public void File_that_cannot_be_sent_is_reported_without_stopping(string path, string reason)
    {
        using var fixture = Create(ScriptRealm.Server);

        var result = fixture.Run($"AddCSLuaFile('{path}') print('after')").ThrowIfFailed();

        Assert.Equal(["after"], result.Output);
        Assert.Contains(reason, Assert.Single(result.NonFatalErrors).Message, StringComparison.Ordinal);
        Assert.Empty(fixture.Environment.ClientFiles);
    }

    [Fact]
    public void Reset_forgets_the_client_files()
    {
        using var fixture = Create(ScriptRealm.Server);
        fixture.Run("AddCSLuaFile()").ThrowIfFailed();

        fixture.Runtime.Reset();

        Assert.Empty(fixture.Environment.ClientFiles);
    }

    public void Dispose() => _directory.Dispose();
}
