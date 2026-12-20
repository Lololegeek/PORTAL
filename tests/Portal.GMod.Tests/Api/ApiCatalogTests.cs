using Portal.GMod.API;
using Portal.GMod.API.Catalog;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Api;

public sealed class ApiCatalogTests
{
    public static TheoryData<string> Names => [.. ApiCatalog.Default.Entries.Select(entry => entry.Name)];

    /// <summary>The catalog must never claim more, or less, than what scripts can really call.</summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void Catalog_matches_the_runtime(string name)
    {
        Assert.True(ApiCatalog.Default.TryGet(name, out var entry));
        using var fixture = new GModFixture(new GModEnvironmentOptions
        {
            Realm = entry.Realm ?? ScriptRealm.Server,
            AllowSimulation = true,
        });

        if (name.EndsWith(".*", StringComparison.Ordinal))
        {
            // A whole library: any member it lacks must raise the compatibility error.
            var library = name[..^2];
            var probe = fixture.Run($"local f = {library}.PortalProbe f()").Error;
            Assert.Equal(LuaErrorKind.UnsupportedApi, probe?.Kind);
            return;
        }

        var expression = name.Split(':') is [var type, var method] ? $"FindMetaTable('{type}').{method}" : name;
        Assert.Equal(["function"], fixture.Run($"print(type({expression}))").Output);
        var error = fixture.Run($"local f = {expression} f()").Error;
        Assert.Equal(entry.IsAvailable, error?.Kind != LuaErrorKind.UnsupportedApi);
    }

    [Fact]
    public void Names_are_case_sensitive()
    {
        Assert.False(ApiCatalog.Default.TryGet("Timer.create", out _));
    }
}
