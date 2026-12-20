using Portal.GMod.Files.Mounts;

namespace Portal.GMod.Tests.Files;

public sealed class FileSortingTests
{
    [Theory]
    [InlineData("dateasc", "c.txt,a.txt,b.txt")]
    [InlineData("datedesc", "b.txt,a.txt,c.txt")]
    public void Files_can_be_sorted_by_date(string sorting, string expected)
    {
        var time = new SteppingTime();
        var mount = new MemoryFileMount(time: time);
        foreach (var name in new[] { "c.txt", "a.txt", "b.txt" })
        {
            Assert.True(mount.Write(name, [], append: false));
        }

        using var fixture = new GModFixture(new() { DataFiles = mount });

        Assert.Equal(
            [expected],
            fixture.Run($"print(table.concat(file.Find('*', 'DATA', '{sorting}'), ','))").ThrowIfFailed().Output);
    }

    /// <summary>A clock that moves one second each time it is read.</summary>
    private sealed class SteppingTime : TimeProvider
    {
        private long _seconds;

        public override DateTimeOffset GetUtcNow() => DateTimeOffset.FromUnixTimeSeconds(++_seconds);
    }
}
