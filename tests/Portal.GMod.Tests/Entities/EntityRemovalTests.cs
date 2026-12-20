namespace Portal.GMod.Tests.Entities;

public sealed class EntityRemovalTests
{
    [Fact]
    public void Entities_are_removed_on_the_next_tick()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            local other = Entity(17)
            a:Remove()
            print(IsValid(a), a:IsMarkedForDeletion(), ents.GetCount(), ents.GetCount(true))
            timer.Advance(0.1)
            print(IsValid(a), a == NULL, other == NULL, Entity(17) == NULL, ents.GetCount(true))
            print(a, a:IsPlayer(), a.price)
            """);

        Assert.Equal(["true\ttrue\t1\t2", "false\ttrue\ttrue\ttrue\t1", "[NULL Entity]\tfalse\tnil"], output);
    }

    [Fact]
    public void A_free_index_is_reused_by_another_entity()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            a.price = 5
            a:Remove()
            timer.Advance(0.1)
            local b = ents.Create("prop_dynamic")
            print(a, b, a == b, b.price)
            """);

        Assert.Equal(["[NULL Entity]\tEntity [17][prop_dynamic]\tfalse\tnil"], output);
    }

    [Fact]
    public void Removal_runs_the_hook_then_the_callbacks_while_the_entity_is_valid()
    {
        var output = GModFixture.Output(
            """
            hook.Add("OnEntityCreated", "log", function(ent) print("created", ent) end)
            hook.Add("EntityRemoved", "log", function(ent, full) print("removed", IsValid(ent), full) end)
            local a = ents.Create("prop_physics")
            a:CallOnRemove("first", function(ent, ...) print("first", ent == a, ...) end, 1, nil, 3)
            a:CallOnRemove("second", function() print("never") end)
            a:CallOnRemove("third", function() print("replaced") end)
            a:CallOnRemove("third", function(ent) print("third", ent:GetClass()) end)
            a:RemoveCallOnRemove("second")
            a:Remove()
            a:Remove()
            timer.Advance(1)
            """);

        Assert.Equal(
            [
                "created\tEntity [17][prop_physics]",
                "removed\ttrue\tfalse",
                "first\ttrue\t1\tnil\t3",
                "third\tprop_physics",
            ],
            output);
    }

    [Fact]
    public void A_failing_callback_is_reported_and_does_not_stop_the_removal()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run(
            """
            hook.Add("EntityRemoved", "bad", function() error("hook") end)
            local a = ents.Create("prop_physics")
            a:CallOnRemove(1, function() error("callback") end)
            a:CallOnRemove(2, function() print("called") end)
            a:Remove()
            timer.Advance(1)
            print(IsValid(a))
            """);

        Assert.Equal(["called", "false"], result.Output);
        Assert.Equal(
            ["test.lua:1: hook", "test.lua:3: callback"],
            result.NonFatalErrors.Select(error => error.Message));
    }

    [Fact]
    public void Attached_entities_are_removed_too_but_not_players()
    {
        var output = GModFixture.Output(
            """
            local a, b, c = ents.Create("a"), ents.Create("b"), ents.Create("c")
            local ply = player.CreateNextBot("Bob")
            b:SetParent(a) c:SetParent(b) ply:SetParent(b)
            hook.Add("EntityRemoved", "log", function(ent) print(ent:GetClass()) end)
            c:Remove() a:Remove()
            timer.Advance(1)
            print(a, b, c, ply, ply:GetParent())
            """);

        Assert.Equal(
            ["c", "a", "b", "[NULL Entity]\t[NULL Entity]\t[NULL Entity]\tPlayer [1][Bob]\t[NULL Entity]"],
            output);
    }

    [Fact]
    public void An_entity_already_removed_with_its_parent_is_not_removed_twice()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("a"), ents.Create("b")
            b:SetParent(a)
            hook.Add("EntityRemoved", "log", function(ent) print(ent:GetClass()) end)
            a:Remove() b:Remove()
            timer.Advance(1)
            print(ents.GetCount(true))
            """);

        Assert.Equal(["a", "b", "1"], output);
    }

    [Fact]
    public void A_long_chain_of_entities_can_be_moved_and_removed()
    {
        var output = GModFixture.Output(
            """
            local first = ents.Create("link")
            local last = first
            for i = 1, 5000 do
                local link = ents.Create("link")
                link:SetParent(last)
                last = link
            end
            first:SetPos(Vector(0, 0, 10))
            print(last:GetPos())
            first:Remove()
            timer.Advance(1)
            print(ents.GetCount(true))
            """);

        Assert.Equal(["0.000000 0.000000 10.000000", "1"], output);
    }

    [Fact]
    public void Safe_removal_ignores_null_players_and_the_map()
    {
        var output = GModFixture.Output(
            """
            local ply, a = player.CreateNextBot("Bob"), ents.Create("a")
            SafeRemoveEntity(NULL) SafeRemoveEntity(nil) SafeRemoveEntity(ply)
            ply:Remove()
            game.GetWorld():Remove()
            SafeRemoveEntityDelayed(a, 2)
            timer.Advance(1)
            print(IsValid(ply), IsValid(a), game.GetWorld())
            timer.Advance(2)
            print(IsValid(a))
            """);

        Assert.Equal(["true\ttrue\tEntity [0][worldspawn]", "false"], output);
    }

    [Fact]
    public void Entities_can_identify_hooks_until_they_are_removed()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("a"), ents.Create("b")
            hook.Add("Test", a, function(self, value) print(self == a, value) end)
            hook.Add("Test", b, function() print("never") end)
            hook.Remove("Test", Entity(18))
            hook.Run("Test", 5)
            a:Remove()
            timer.Advance(1)
            hook.Run("Test", 6)
            print(table.IsEmpty(hook.GetTable().Test || {}))
            """);

        Assert.Equal(["true\t5", "true"], output);
    }

    [Fact]
    public void Unloading_a_script_forgets_its_callbacks()
    {
        using var fixture = new GModFixture();
        var script = fixture.Runtime.LoadScript("addon.lua", "Entity(17):CallOnRemove('x', function() print('never') end)");
        fixture.Run("ents.Create('a')").ThrowIfFailed();
        script.Execute().ThrowIfFailed();

        script.Unload();

        Assert.Empty(fixture.Run("Entity(17):Remove() timer.Advance(1)").ThrowIfFailed().Output);
    }
}
