using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Entities;

public sealed class PlayerTests
{
    private static readonly PlayerProfile _alice = new("Alice", new SteamId(14199));

    [Fact]
    public void Connection_runs_the_hooks_in_order()
    {
        using var fixture = new GModFixture();
        fixture.Run(
            """
            hook.Add("PlayerConnect", "log", function(name, ip) print("connect", name, ip, player.GetCount()) end)
            hook.Add("OnEntityCreated", "log", function(ent) if ent:GetClass() ~= "predicted_viewmodel" then print("created", ent) end end)
            hook.Add("PlayerAuthed", "log", function(ply, id, unique) print("authed", id, type(unique)) end)
            hook.Add("PlayerInitialSpawn", "log", function(ply) print("initial", ply:Alive(), ply:Team()) end)
            hook.Add("PlayerSpawn", "log", function(ply) print("spawn", ply:Alive(), ply:Health()) end)
            """).ThrowIfFailed();

        var result = fixture.Runtime.Execute(() => fixture.Environment.Players.Connect(_alice));

        Assert.Equal(
            [
                "connect\tAlice\t127.0.0.1:27005\t0",
                "created\tPlayer [1][Alice]",
                "authed\tSTEAM_0:1:7099\tstring",
                "initial\tfalse\t1001",
                "spawn\ttrue\t100",
            ],
            result.ThrowIfFailed().Output);
    }

    [Fact]
    public void Players_know_who_they_are()
    {
        using var fixture = new GModFixture();
        fixture.Run(string.Empty).ThrowIfFailed();
        fixture.Runtime.Execute(() => fixture.Environment.Players.Connect(_alice)).ThrowIfFailed();

        var output = fixture.Run(
            """
            timer.Advance(3)
            local ply = Entity(1)
            print(ply, type(ply), TypeID(ply), isentity(ply), ply:IsPlayer(), ply:GetClass())
            print(ply:Nick(), ply:Name(), ply:GetName(), ply:UserID(), Player(ply:UserID()) == ply)
            print(ply:SteamID(), ply:SteamID64(), ply:AccountID(), ply:IPAddress(), ply:TimeConnected())
            print(ply:IsBot(), ply:IsFullyAuthenticated(), ply:IsConnected(), ply:IsListenServerHost())
            print(player.GetBySteamID("steam_0:1:7099") == ply, player.GetBySteamID64(ply:SteamID64()) == ply)
            print(player.GetByAccountID(14199) == ply, player.GetByUniqueID(ply:UniqueID()) == ply)
            print(player.GetBySteamID("x"), Player(99), player.GetByID(0) == ply, player.GetByID(1))
            """).ThrowIfFailed().Output;

        Assert.Equal(
            [
                "Player [1][Alice]\tPlayer\t9\ttrue\ttrue\tplayer",
                "Alice\tAlice\tAlice\t1\ttrue",
                "STEAM_0:1:7099\t76561197960279927\t14199\t127.0.0.1:27005\t3",
                "false\ttrue\ttrue\tfalse",
                "true\ttrue",
                "true\ttrue",
                "false\t[NULL Entity]\ttrue\t[NULL Entity]",
            ],
            output);
    }

    [Fact]
    public void Bots_have_their_own_identifiers()
    {
        var output = GModFixture.Output(
            """
            local a, b = player.CreateNextBot("A"), player.CreateNextBot("B")
            print(a:SteamID(), a:SteamID64(), b:SteamID64(), b:AccountID(), a:IsBot(), a:IPAddress())
            print(player.GetCount(), #player.GetBots(), #player.GetHumans(), #player.GetAll())
            for i, ply in player.Iterator() do print(i, ply) end
            """);

        Assert.Equal(
            [
                "BOT\t90071996842377216\t90071996842377217\t1\ttrue\tError!",
                "2\t2\t0\t2",
                "1\tPlayer [1][A]",
                "2\tPlayer [2][B]",
            ],
            output);
    }

    [Fact]
    public void Full_server_refuses_players()
    {
        using var fixture = new GModFixture(new() { World = new SimulatedWorld { MaxPlayers = 2 } });

        var output = fixture.Run(
            "for i = 1, 3 do print(player.CreateNextBot('Bot' .. i)) end print(ents.Create('a'):GetClass())").ThrowIfFailed().Output;

        Assert.Equal(["Player [1][Bot1]", "Player [2][Bot2]", "[NULL Entity]", "a"], output);
    }

    [Fact]
    public void Single_player_game_has_no_bots()
    {
        using var fixture = new GModFixture(new() { World = new SimulatedWorld { MaxPlayers = 1 } });

        Assert.Equal(
            ["true\t[NULL Entity]"],
            fixture.Run("print(game.SinglePlayer(), player.CreateNextBot('x'))").ThrowIfFailed().Output);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(129)]
    public void World_needs_a_valid_number_of_slots(int maxPlayers)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GModFixture(new() { World = new SimulatedWorld { MaxPlayers = maxPlayers } }));
    }

    [Fact]
    public void Kicked_player_leaves_on_the_next_tick()
    {
        var output = GModFixture.Output(
            """
            hook.Add("PlayerDisconnected", "log", function(ply) print("left", ply:Nick()) end)
            hook.Add("EntityRemoved", "log", function(ent) if ent:GetClass() ~= "predicted_viewmodel" then print("removed", ent) end end)
            local ply = player.CreateNextBot("Bob")
            ply:Kick("bye")
            print(IsValid(ply))
            timer.Advance(1)
            print(IsValid(ply), ply, ply == NULL, player.GetCount(), type(ply))
            print(player.CreateNextBot("Eve"):UserID())
            """);

        Assert.Equal(
            ["true", "left\tBob", "removed\tPlayer [1][Bob]", "false\t[NULL Entity]\ttrue\t0\tPlayer", "2"],
            output);
    }

    [Fact]
    public void Death_and_respawn()
    {
        var output = GModFixture.Output(
            """
            local ply = player.CreateNextBot("Bob")
            hook.Add("PlayerDeath", "log", function(victim, weapon, killer)
                print("death", victim == ply, weapon == ply, killer == ply, ply:Alive())
            end)
            hook.Add("PlayerSilentDeath", "log", function() print("silent", ply:Alive()) end)
            hook.Add("PostPlayerDeath", "log", function() print("post", ply:Alive()) end)
            ply:Kill() ply:Kill()
            print(ply:Health())
            ply:SetArmor(50)
            ply:Spawn()
            print(ply:Alive(), ply:Health(), ply:Armor())
            ply:KillSilent()
            """);

        Assert.Equal(
            ["death\ttrue\ttrue\ttrue\tfalse", "post\tfalse", "0", "true\t100\t0", "silent\ttrue", "post\tfalse"],
            output);
    }

    [Fact]
    public void Groups_flags_and_scores()
    {
        var output = GModFixture.Output(
            """
            local ply = player.CreateNextBot("Bob")
            print(ply:GetUserGroup(), ply:IsAdmin(), ply:IsSuperAdmin())
            ply:SetUserGroup("admin") print(ply:IsAdmin(), ply:IsSuperAdmin())
            ply:SetUserGroup("superadmin") print(ply:IsAdmin(), ply:IsSuperAdmin(), ply:IsUserGroup("superadmin"))
            ply:Freeze(true) ply:GodEnable() print(ply:IsFrozen(), ply:HasGodMode())
            ply:Freeze(false) ply:GodDisable() print(ply:IsFrozen(), ply:HasGodMode())
            ply:AddFrags(2) ply:AddFrags(-3) ply:SetDeaths(4) ply:AddDeaths(1) ply:SetMaxArmor(150)
            print(ply:Frags(), ply:Deaths(), ply:GetMaxArmor())
            ply:SetTeam(99999) print(ply:Team())
            """);

        Assert.Equal(
            [
                "user\tfalse\tfalse", "true\tfalse", "true\ttrue\ttrue", "true\ttrue", "false\tfalse",
                "-1\t5\t150", "32767",
            ],
            output);
    }

    [Fact]
    public void View_is_above_the_feet()
    {
        var output = GModFixture.Output(
            """
            local ply = player.CreateNextBot("Bob")
            ply:SetEyeAngles(Angle(90, 30, 0))
            print(ply:GetShootPos(), ply:EyePos() == ply:GetShootPos())
            print(ply:EyeAngles(), ply:GetAngles())
            print(ply:GetAimVector():IsEqualTol(Vector(0, 0, -1), 0.001))
            """);

        Assert.Equal(
            ["0.000000 0.000000 64.000000\ttrue", "90.000 30.000 0.000\t0.000 30.000 0.000", "true"],
            output);
    }

    [Fact]
    public void Messages_go_to_the_output_when_the_player_has_no_screen()
    {
        var output = GModFixture.Output(
            """
            local a, b = player.CreateNextBot("A"), player.CreateNextBot("B")
            a:ChatPrint("hello") b:PrintMessage(HUD_PRINTCENTER, "center\n") PrintMessage(HUD_PRINTTALK, "all")
            print(pcall(PrintMessage, 9, "x"))
            """);

        Assert.Equal(["[to A] hello", "[to B] center", "[to A] all", "[to B] all"], output.Take(4));
        Assert.StartsWith("false\t", output[4], StringComparison.Ordinal);
    }

    [Fact]
    public void Failing_hook_does_not_prevent_the_connection()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run(
            """
            hook.Add("PlayerInitialSpawn", "bad", function() error("x") end)
            print(player.CreateNextBot("Bob"):Alive())
            """);

        Assert.Equal(["true"], result.Output);
        Assert.Single(result.NonFatalErrors);
    }

    [Fact]
    public void Engine_events_go_through_a_replaced_hook_library()
    {
        var output = GModFixture.Output(
            """
            function hook.Call(name, gamemode, ...) print(name, ...) end
            ents.Create("a")
            """);

        Assert.Equal(["OnEntityCreated\tEntity [17][a]"], output);
    }

    [Theory]
    [InlineData("util.SteamIDTo64('STEAM_0:1:7099')", "76561197960279927")]
    [InlineData("util.SteamIDTo64('STEAM_0:2:7099'), util.SteamIDTo64('BOT')", "0 0")]
    [InlineData("util.SteamIDFrom64('76561197960279927')", "STEAM_0:1:7099")]
    [InlineData("util.SteamIDFrom64('x')", "STEAM_0:0:0")]
    public void Converts_steam_identifiers(string expression, string expected)
    {
        Assert.Equal(expected, GModFixture.Evaluate(expression));
    }

    [Fact]
    public void Client_realm_does_not_run_server_hooks()
    {
        using var fixture = new GModFixture(new() { Realm = ScriptRealm.Client });
        fixture.Run("hook.Add('PlayerInitialSpawn', 'x', function() print('never') end)").ThrowIfFailed();

        var result = fixture.Runtime.Execute(() => fixture.Environment.Players.Connect(_alice));

        Assert.Empty(result.ThrowIfFailed().Output);
        Assert.Equal(["1"], fixture.Run("print(player.GetCount())").Output);
    }
}
