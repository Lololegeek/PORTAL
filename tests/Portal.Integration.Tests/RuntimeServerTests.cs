namespace Portal.Integration.Tests;

public sealed class RuntimeServerTests : IDisposable
{
    private readonly DirectoryInfo _server = Directory.CreateTempSubdirectory("portal-server-");

    public void Dispose() => _server.Delete(recursive: true);

    private void Write(string path, string content)
    {
        var file = new FileInfo(Path.Combine(_server.FullName, path));
        file.Directory!.Create();
        File.WriteAllText(file.FullName, content);
    }

    [Theory]
    [InlineData]
    [InlineData("--in-process")]
    public async Task Starts_a_server_with_its_addons(params string[] options)
    {
        Write("gamemodes/rp/gamemode/init.lua",
            "function GM:PlayerInitialSpawn(ply) print('welcome ' .. ply:Nick()) ents.Create('printer'):Spawn() end");
        Write("addons/money/lua/entities/printer.lua",
            "ENT.Type = 'anim' function ENT:Think() print('printing') self:NextThink(CurTime() + 1) return true end");
        Write("addons/money/lua/autorun/money.lua", "print('money')");
        Write("test.lua", "print('script', GAMEMODE.FolderName)");

        var result = await CliRunner.RunAsync(
            [
                "runtime", "server", _server.FullName, "--gamemode", "rp", "--player", "Al", "--advance", "1.5",
                "--script", Path.Combine(_server.FullName, "test.lua"), .. options,
            ]);

        Assert.Equal(
            new CliResult(0, "warning: the server does not have the map 'gm_construct': it has no entities\nmoney\nscript\trp\nwelcome Al\nprinting\nprinting\n", string.Empty),
            result);
    }

    [Fact]
    public async Task Starts_the_client_of_each_player()
    {
        Write("gamemodes/rp/gamemode/init.lua",
            "util.AddNetworkString('hi') function GM:PlayerInitialSpawn(ply) net.Start('hi') net.Send(ply) end");
        Write("gamemodes/rp/gamemode/cl_init.lua",
            """
            net.Receive("hi", function() print("hi", LocalPlayer()) end)
            function GM:Initialize() print("initialize", IsValid(LocalPlayer())) end
            function GM:InitPostEntity() print("entities", IsValid(LocalPlayer())) end
            """);

        var result = await CliRunner.RunAsync(
            "runtime", "server", _server.FullName, "--gamemode", "rp", "--player", "Al", "--clients");

        Assert.Equal(
            new CliResult(0, "warning: the server does not have the map 'gm_construct': it has no entities\n[Al] initialize\tfalse\n[Al] entities\ttrue\n[Al] hi\tPlayer [1][Al]\n", string.Empty),
            result);
    }

    [Fact]
    public async Task Reports_what_fails()
    {
        Write("gamemodes/rp/gamemode/init.lua", "http.Fetch('x')");

        var result = await CliRunner.RunAsync("runtime", "server", _server.FullName, "--gamemode", "rp");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("compatibility error: rp/gamemode/init.lua:1:", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("missing", "rp", "directory not found")]
    [InlineData(".", "../rp", "must be the name of a directory")]
    [InlineData(".", "rp", "'rp' cannot start")]
    public async Task Bad_server_is_an_error(string directory, string gamemode, string message)
    {
        var path = Path.Combine(_server.FullName, directory);

        var result = await CliRunner.RunAsync("runtime", "server", path, "--gamemode", gamemode);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.Error, StringComparison.Ordinal);
    }
}
