using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Scripted;

public sealed class ScriptedEntityTests
{
    [Fact]
    public void Life_of_an_entity()
    {
        var output = GModFixture.Output(
            """
            local ENT = { Type = "anim", Price = 10 }
            function ENT:SetupDataTables() print("tables", self) end
            function ENT:Initialize() print("initialize", self.Price) self.Price = 20 end
            function ENT:OnRemove(full) print("remove", IsValid(self), full) end
            scripted_ents.Register(ENT, "printer")
            hook.Add("OnEntityCreated", "log", function(ent) print("created", ent.Price) end)

            local a, b = ents.Create("printer"), ents.Create("prop_physics")
            a:Spawn() a:Spawn()
            print(a:IsScripted(), b:IsScripted(), a.Price, scripted_ents.Get("printer").Price)
            a:Remove()
            timer.Advance(1)
            """);

        Assert.Equal(
            [
                "tables\tEntity [17][printer]", "created\t10", "created\tnil", "initialize\t10", "true\tfalse\t20\t10",
                "remove\ttrue\tfalse",
            ],
            output);
    }

    [Fact]
    public void Client_declares_variables_after_the_creation_hook()
    {
        using var fixture = new GModFixture(new() { Realm = ScriptRealm.Client });
        fixture.Run(
            """
            scripted_ents.Register({ Type = "anim", SetupDataTables = function() print("tables") end }, "printer")
            hook.Add("OnEntityCreated", "log", function() print("created") end)
            """).ThrowIfFailed();

        var result = fixture.Runtime.Execute(() => fixture.Environment.Entities.Create("printer"));

        Assert.Equal(["created", "tables"], result.ThrowIfFailed().Output);
    }

    [Fact]
    public void Think_runs_every_fifth_of_a_second_by_default()
    {
        var output = GModFixture.Output(
            """
            local times = {}
            scripted_ents.Register({ Type = "anim", Think = function() table.insert(times, math.Round(CurTime(), 3)) end }, "a")
            local a = ents.Create("a")
            timer.Advance(1)
            print(#times)
            a:Spawn()
            timer.Advance(0.5)
            print(table.concat(times, " "))
            a:Remove()
            timer.Advance(1)
            print(#times)
            """);

        Assert.Equal(["0", "1.015 1.215 1.415", "3"], output);
    }

    [Fact]
    public void Think_time_can_be_chosen()
    {
        var output = GModFixture.Output(
            """
            local function create(name, think)
                scripted_ents.Register({ Type = "anim", Think = think }, name)
                local ent = ents.Create(name)
                ent:Spawn()
                return ent
            end

            local kept, ignored, late = 0, 0, 0
            create("kept", function(self) kept = kept + 1 self:NextThink(CurTime() + 1) return true end)
            create("ignored", function(self) ignored = ignored + 1 self:NextThink(CurTime() + 1) end)
            create("late", function() late = late + 1 end):NextThink(CurTime() + 5)
            timer.Advance(1.5)
            print(kept, ignored, late)
            timer.Advance(3.6)
            print(late)
            """);

        Assert.Equal(["2\t8\t0", "1"], output);
    }

    [Fact]
    public void Key_values_reach_the_entity()
    {
        var output = GModFixture.Output(
            """
            local ENT = { Type = "anim" }
            function ENT:KeyValue(key, value) print(key, value, type(value)) return key == "mine" end
            scripted_ents.Register(ENT, "a")
            local a = ents.Create("a")
            a:SetKeyValue("mine", 5) a:SetKeyValue("other", "x")
            print(a:GetKeyValues().mine, a:GetKeyValues().other)
            """);

        Assert.Equal(["mine\t5\tstring", "other\tx\tstring", "nil\tx"], output);
    }

    [Fact]
    public void Use_reaches_scripted_entities_only()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run(
            """
            scripted_ents.Register({ Type = "anim", Use = function(self, ...) print(self, ...) end }, "a")
            local ply = player.CreateNextBot("Bob")
            ents.Create("a"):Use(ply)
            ents.Create("a"):Use(ply, ply, USE_TOGGLE, 2)
            ents.Create("prop_physics"):Use(ply)
            """);

        Assert.Equal(
            [
                "Entity [17][a]\tPlayer [1][Bob]\t[NULL Entity]\t1\t0",
                "Entity [18][a]\tPlayer [1][Bob]\tPlayer [1][Bob]\t3\t2",
            ],
            result.Output);
        Assert.Equal(LuaErrorKind.UnsupportedApi, result.Error?.Kind);
    }

    [Fact]
    public void Failing_methods_are_reported_and_do_not_stop_the_game()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run(
            """
            local function fail() error("x") end
            scripted_ents.Register({ Type = "anim", Initialize = fail, Think = fail, OnRemove = fail }, "a")
            local a = ents.Create("a")
            a:Spawn()
            timer.Advance(0.3)
            a:Remove()
            timer.Advance(1)
            print(IsValid(a))
            """);

        Assert.Equal(["false"], result.Output);
        Assert.Equal(4, result.NonFatalErrors.Count);
    }

    [Fact]
    public void Weapons_are_entities_too()
    {
        var output = GModFixture.Output(
            """
            local SWEP = { Primary = { Ammo = "pistol" } }
            function SWEP:Initialize() print("initialize", self.Primary.Ammo, self.Primary.ClipSize) end
            weapons.Register(SWEP, "keys")
            local keys = ents.Create("keys")
            keys:Spawn()
            print(keys:IsWeapon(), keys:IsScripted(), keys:GetClass())
            """);

        Assert.Equal(["initialize\tpistol\t-1", "true\ttrue\tkeys"], output);
    }
}
