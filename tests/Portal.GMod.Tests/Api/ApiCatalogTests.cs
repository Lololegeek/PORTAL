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
        using var fixture = new GModFixture();

        Assert.Equal(["function"], fixture.Run($"print(type({name}))").Output);
        var error = fixture.Run($"{name}()").Error;
        Assert.Equal(entry.IsAvailable, error?.Kind != LuaErrorKind.UnsupportedApi);
    }

    [Fact]
    public void Names_are_case_sensitive()
    {
        Assert.False(ApiCatalog.Default.TryGet("Timer.create", out _));
    }
}
