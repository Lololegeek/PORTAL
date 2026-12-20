using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Entities.Model;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Gamemodes;

public sealed class GameSessionTests : IDisposable
{
    private readonly TemporaryLuaDirectory _server = new();

    public void Dispose() => _server.Dispose();

    private GModFixture CreateServer(ScriptRealm realm = ScriptRealm.Server)
    {
        var files = new OverlayFileMount(
        [
            new DirectoryFileMount(Path.Combine(_server.FullPath, "gamemodes"), ".lua"),
            new DirectoryFileMount(Path.Combine(_server.FullPath, "lua"), ".lua"),
        ]);
        return new GModFixture(new GModEnvironmentOptions
        {
            Realm = realm,
            AllowSimulation = true,
            LuaFiles = files,
            ModuleResolver = new MountModuleResolver(files),
        });
    }

    private static LuaExecutionResult Start(GModFixture fixture, string name) =>
        fixture.Runtime.Execute(() => fixture.Environment.Game.Start(name));

    [Fact]
    public void Files_load_in_the_documented_order()
    {
        _server.Write("gamemodes/base/gamemode/init.lua", "print('base', GM.FolderName)");
        _server.Write("lua/autorun/b.lua", "print('autorun b')");
        _server.Write("lua/autorun/a.lua", "print('autorun a')");
        _server.Write("lua/autorun/server/c.lua", "print('autorun server')");
        _server.Write("lua/autorun/client/d.lua", "print('never')");
        _server.Write("gamemodes/rp/gamemode/init.lua", "print('gamemode', GM.Folder) include('shared.lua')");
        _server.Write("gamemodes/rp/gamemode/shared.lua", "print('shared')");
        _server.Write("gamemodes/rp/entities/weapons/keys.lua", "print('weapon', SWEP.Folder, SWEP.Base)");
        _server.Write("gamemodes/rp/entities/entities/printer/init.lua", "print('entity', ENT.Folder)");
        _server.Write("lua/entities/crate.lua", "print('addon entity', ENT.Folder)");
        using var fixture = CreateServer();

        var result = Start(fixture, "rp");

        Assert.Equal(
            [
                "base\tbase", "autorun a", "autorun b", "autorun server", "gamemode\tgamemodes/rp", "shared",
                "weapon\tweapons/keys\tweapon_base", "entity\tentities/printer", "addon entity\tentities/crate",
                "WARNING: Scripted entity crate has an invalid base entity!",
            ],
            result.ThrowIfFailed().Output.Where(line => !line.Contains("printer has", StringComparison.Ordinal)
                && !line.StartsWith("ERROR", StringComparison.Ordinal)));
        Assert.Equal(["nil\tnil\tnil\trp"], fixture.Run("print(GM, ENT, SWEP, engine.ActiveGamemode())").Output);
    }

    [Fact]
    public void Derived_gamemode_inherits_and_calls_its_base()
    {
        _server.Write("gamemodes/parent/gamemode/init.lua",
            "GM.Name = 'Parent' function GM:Greet(who) return 'hello ' .. who end function GM:Only() return 'parent' end");
        _server.Write("gamemodes/child/gamemode/init.lua",
            """
            DeriveGamemode("parent")
            DEFINE_BASECLASS("gamemode_parent")
            GM.Name = "Child"
            function GM:Greet(who) return BaseClass.Greet(self, who) .. "!" end
            print(GM.FolderName, GM.DerivedFrom)
            """);
        using var fixture = CreateServer();

        Assert.Equal(["child\tparent"], Start(fixture, "child").ThrowIfFailed().Output);
        var output = fixture.Run(
            """
            print(GAMEMODE.Name, GAMEMODE:Only(), GAMEMODE.BaseClass.Name, GAMEMODE.BaseClass.BaseClass.Name)
            print(gamemode.Call("Greet", "you"), hook.Run("Greet", "me"), gamemode.Call("Missing"))
            print(gmod.GetGamemode() == GAMEMODE, gamemode.Get("parent").Name, gamemode.Get("x"))
            """).ThrowIfFailed().Output;

        Assert.Equal(["Child\tparent\tParent\tBase", "hello you!\thello me!\tfalse", "true\tParent\tnil"], output);
    }

    [Fact]
    public void Events_run_the_hooks_then_the_gamemode()
    {
        _server.Write("lua/autorun/hooks.lua",
            """
            for _, name in ipairs({ "PreGamemodeLoaded", "OnGamemodeLoaded", "PostGamemodeLoaded", "Initialize", "InitPostEntity" }) do
                hook.Add(name, "log", function() print(name, gmod.GetGamemode() != nil) end)
            end
            """);
        _server.Write("gamemodes/rp/gamemode/init.lua",
            """
            function GM:Initialize() print("gamemode") end
            function GM:PlayerSpawn(ply) print("spawn", ply) end
            function GM:Think() self.Ticks = (self.Ticks || 0) + 1 end
            """);
        using var fixture = CreateServer();

        Assert.Equal(
            [
                "PreGamemodeLoaded\tfalse", "OnGamemodeLoaded\ttrue", "PostGamemodeLoaded\ttrue", "Initialize\ttrue",
                "gamemode", "InitPostEntity\ttrue",
            ],
            Start(fixture, "rp").ThrowIfFailed().Output);
        var spawn = fixture.Runtime.Execute(
            () => fixture.Environment.Players.Connect(new PlayerProfile("Al", new SteamId(1))));
        Assert.Equal(["spawn\tPlayer [1][Al]"], spawn.Output);
        Assert.Equal(["10"], fixture.Run("timer.Advance(0.15) print(GAMEMODE.Ticks)").ThrowIfFailed().Output);
    }

    [Fact]
    public void Classes_can_be_used_and_call_their_base()
    {
        _server.Write("gamemodes/rp/gamemode/init.lua", string.Empty);
        _server.Write("gamemodes/rp/entities/entities/Printer/shared.lua",
            "ENT.Type = 'anim' ENT.Base = 'base_anim' DEFINE_BASECLASS('machine') function ENT:Initialize() BaseClass.Initialize(self) end");
        _server.Write("lua/entities/machine.lua",
            "ENT.Type = 'anim' function ENT:Initialize() print('machine', self) end");
        using var fixture = CreateServer();
        Start(fixture, "rp").ThrowIfFailed();

        Assert.Equal(
            ["machine\tEntity [17][printer]"],
            fixture.Run("ents.Create('printer'):Spawn()").ThrowIfFailed().Output);
    }

    [Fact]
    public void Failing_files_are_reported_and_the_others_load()
    {
        _server.Write("lua/autorun/a.lua", "error('a')");
        _server.Write("lua/autorun/b.lua", "local = 1");
        _server.Write("gamemodes/rp/gamemode/init.lua", "GM.Name = 'RP' error('c')");
        _server.Write("lua/entities/bad.lua", "ENT.Type = 'anim' error('d')");
        _server.Write("lua/entities/good.lua", "ENT.Type = 'anim'");
        using var fixture = CreateServer();

        var result = Start(fixture, "rp");

        Assert.Null(result.Error);
        Assert.Equal(4, result.NonFatalErrors.Count);
        Assert.Equal(
            ["RP\tnil\tgood"],
            fixture.Run("print(GAMEMODE.Name, scripted_ents.Get('bad'), scripted_ents.Get('good').ClassName)").Output);
    }

    [Fact]
    public void Missing_gamemode_stops_the_start()
    {
        using var fixture = CreateServer();

        var result = Start(fixture, "rp");

        Assert.Contains("'rp' cannot start", result.Error?.Message, StringComparison.Ordinal);
        Assert.Contains("rp/gamemode/init.lua", Assert.Single(result.NonFatalErrors).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Gamemode_that_derives_from_itself_is_reported()
    {
        _server.Write("gamemodes/a/gamemode/init.lua", "DeriveGamemode('b')");
        _server.Write("gamemodes/b/gamemode/init.lua", "DeriveGamemode('a')");
        using var fixture = CreateServer();

        var result = Start(fixture, "a");

        Assert.Null(result.Error);
        Assert.Contains("'a' derives from itself", Assert.Single(result.NonFatalErrors).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Client_loads_its_own_files()
    {
        _server.Write("gamemodes/rp/gamemode/cl_init.lua", "print('client')");
        _server.Write("gamemodes/rp/gamemode/init.lua", "print('never')");
        _server.Write("lua/autorun/client/a.lua", "print('autorun client')");
        _server.Write("lua/entities/a/cl_init.lua", "print('entity') ENT.Type = 'anim'");
        using var fixture = CreateServer(ScriptRealm.Client);

        Assert.Equal(["autorun client", "client", "entity"], Start(fixture, "rp").ThrowIfFailed().Output);
    }

    [Fact]
    public void Game_starts_once()
    {
        using var fixture = CreateServer();
        Start(fixture, "base").ThrowIfFailed();

        Assert.Throws<InvalidOperationException>(() => fixture.Environment.Game.Start("base"));
    }

    [Fact]
    public void Registering_the_current_gamemode_again_updates_it()
    {
        using var fixture = CreateServer();
        Start(fixture, "base").ThrowIfFailed();

        var output = fixture.Run(
            """
            gamemode.Register({ Value = 5, OnReloaded = function(self) print("reloaded", self.Value) end }, "base")
            print(GAMEMODE.Value, GAMEMODE.Name)
            """).ThrowIfFailed().Output;

        Assert.Equal(["reloaded\t5", "5\tBase"], output);
    }
}
