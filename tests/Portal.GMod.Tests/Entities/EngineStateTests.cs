namespace Portal.GMod.Tests.Entities;

/// <summary>The engine state that scripts set and read back, which the simulated world keeps.</summary>
public sealed class EngineStateTests
{
    [Fact]
    public void Effects_are_flags_that_can_be_added_and_removed()
    {
        var output = GModFixture.Output(
            """
            local e = ents.Create("prop_physics")
            e:AddEffects(4)
            print(e:GetEffects(), e:IsEffectActive(4), e:IsEffectActive(8))
            e:RemoveEffects(4)
            print(e:GetEffects())
            """);

        Assert.Equal(["4\ttrue\tfalse", "0"], output);
    }

    [Fact]
    public void Not_solid_only_changes_its_own_flag()
    {
        var output = GModFixture.Output(
            """
            local e = ents.Create("prop_physics")
            e:AddSolidFlags(1)
            e:SetNotSolid(true)
            print(e:GetSolidFlags())
            e:SetNotSolid(false)
            print(e:GetSolidFlags())
            """);

        Assert.Equal(["5", "1"], output);
    }

    [Fact]
    public void Body_groups_keep_one_sub_model_each()
    {
        var output = GModFixture.Output(
            """
            local e = ents.Create("prop_physics")
            e:SetBodygroup(1, 3)
            print(e:GetBodygroup(1), e:GetBodygroup(0))
            e:SetBodyGroups("12")
            print(e:GetBodygroup(0), e:GetBodygroup(1))
            """);

        Assert.Equal(["3\t0", "1\t2"], output);
    }

    [Fact]
    public void Players_walk_and_are_not_in_a_vehicle()
    {
        var output = GModFixture.Output(
            """
            local bob = player.CreateNextBot("Bob")
            print(bob:GetMoveType(), ents.Create("prop_physics"):GetMoveType(), bob:InVehicle(), bob:GetVehicle())
            """);

        Assert.Equal(["2\t0\tfalse\t[NULL Entity]"], output);
    }

    [Fact]
    public void Entities_that_were_delete_on_remove_go_with_their_owner()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            local b = ents.Create("prop_physics")
            a:DeleteOnRemove(b)
            a:Remove()
            timer.Advance(0.1)
            print(IsValid(a), IsValid(b))
            """);

        Assert.Equal(["false\tfalse"], output);
    }

    [Fact]
    public void Dont_delete_on_remove_keeps_the_entity()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            local b = ents.Create("prop_physics")
            a:DeleteOnRemove(b)
            a:DontDeleteOnRemove(b)
            a:Remove()
            timer.Advance(0.1)
            print(IsValid(b))
            """);

        Assert.Equal(["true"], output);
    }
}
