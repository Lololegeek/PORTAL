namespace Portal.Integration.Tests;

public sealed class ClientSimulationTests
{
    [Theory]
    [InlineData]
    [InlineData("--in-process")]
    public async Task Server_and_clients_exchange_messages(params string[] options)
    {
        var result = await CliRunner.RunAsync(
            [
                "runtime", "run", CliRunner.Sample("network/shop.lua"), "--clients", "--player", "Al", "--player", "Bo",
                "--advance", "0.1", .. options,
            ]);

        Assert.Equal(
            new CliResult(
                0,
                """
                [Al] [NULL Entity]
                [Bo] [NULL Entity]
                Al buys Al's hat
                Bo buys Bo's hat
                [Al] Al's hat	Player [1][Al]	0	0
                [Bo] Al's hat	Player [1][Al]	0	0
                [Al] Bo's hat	Player [2][Bo]	0	0
                [Bo] Bo's hat	Player [2][Bo]	0	0

                """.ReplaceLineEndings("\n"),
                string.Empty),
            result);
    }

    [Fact]
    public async Task Messages_sent_during_the_connection_arrive()
    {
        using var script = new TemporaryScript(
            """
            if SERVER then
                util.AddNetworkString("hi")
                hook.Add("PlayerInitialSpawn", "hi", function(ply) net.Start("hi") net.Send(ply) end)
                net.Receive("hi", function() print("answer") end)
            else
                net.Receive("hi", function() print("hi") net.Start("hi") net.SendToServer() end)
            end
            """);

        var result = await CliRunner.RunAsync("runtime", "run", script.FilePath, "--clients", "--player", "Al");

        Assert.Equal(new CliResult(0, "[Al] hi\nanswer\n", string.Empty), result);
    }

    [Fact]
    public async Task Client_follows_the_players_of_the_server()
    {
        using var script = new TemporaryScript(
            """
            if SERVER then
                timer.Simple(0.1, function() player.CreateNextBot("Bot") end)
                timer.Simple(0.2, function() Player(1):Kick("bye") end)
            else
                local function log(name) print(name, player.GetCount()) end
                timer.Create("count", 0.15, 0, function() log(LocalPlayer():Nick()) end)
            end
            """);

        var result = await CliRunner.RunAsync(
            "runtime", "run", script.FilePath, "--clients", "--player", "Al", "--player", "Bo", "--advance", "0.4");

        Assert.Equal(
            new CliResult(0, "[Al] Al\t3\n[Bo] Bo\t3\n[Bo] Bo\t2\n", string.Empty),
            result);
    }

    [Fact]
    public async Task Client_errors_name_the_player_and_do_not_stop_the_server()
    {
        using var script = new TemporaryScript("if CLIENT then error('x') end timer.Simple(0, function() print('on') end)");

        var result = await CliRunner.RunAsync(
            "runtime", "run", script.FilePath, "--clients", "--player", "Al", "--advance", "0.1");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("on\n", result.Output);
        Assert.Contains("[Al] ", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Endless_conversation_is_stopped_by_the_limits()
    {
        using var script = new TemporaryScript(
            """
            if SERVER then util.AddNetworkString("a") end
            local function send() net.Start("a") if SERVER then net.Broadcast() else net.SendToServer() end end
            net.Receive("a", function() for i = 1, 10000 do end send() end)
            if CLIENT then send() end
            """);

        var result = await CliRunner.RunAsync(
            "runtime", "run", script.FilePath, "--clients", "--player", "Al", "--advance", "1000",
            "--max-instructions", "500000");

        Assert.Equal(3, result.ExitCode);
        Assert.Contains("instruction limit together", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Clients_need_a_server()
    {
        using var script = new TemporaryScript("print(1)");

        var result = await CliRunner.RunAsync("runtime", "run", script.FilePath, "--clients", "--realm", "client");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("needs the server realm", result.Error, StringComparison.Ordinal);
    }
}
