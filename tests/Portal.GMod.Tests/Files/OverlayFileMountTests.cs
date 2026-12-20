using System.Text;
using Portal.GMod.Files.Mounts;

namespace Portal.GMod.Tests.Files;

public sealed class OverlayFileMountTests
{
    [Fact]
    public void First_mount_hides_the_files_of_the_next_ones()
    {
        var first = new MemoryFileMount();
        var second = new MemoryFileMount();
        first.CreateDirectory("a");
        second.CreateDirectory("a");
        first.Write("a/x.lua", "first"u8, append: false);
        second.Write("a/X.lua", "second"u8, append: false);
        second.Write("a/y.lua", "other"u8, append: false);
        var overlay = new OverlayFileMount([first, second]);

        Assert.Equal(["x.lua", "y.lua"], overlay.List("a").Select(entry => entry.Name).Order());
        Assert.Equal("first", Encoding.UTF8.GetString(overlay.Read("a/x.lua")!));
        Assert.Equal("other", Encoding.UTF8.GetString(overlay.Read("a/y.lua")!));
        Assert.True(overlay.Find("a")?.IsDirectory);
        Assert.Null(overlay.Find("b"));
        Assert.Null(overlay.Read("b"));
    }
}
