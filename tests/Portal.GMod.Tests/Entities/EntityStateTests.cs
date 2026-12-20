namespace Portal.GMod.Tests.Entities;

public sealed class EntityStateTests
{
    [Fact]
    public void Appearance_can_be_changed()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            print(a:GetModel(), a:GetSkin(), a:GetMaterial() == "", a:GetColor())
            a:SetModel("Models/Crate.mdl") a:SetModel("")
            a:SetSkin(2) a:SetMaterial("models/wireframe")
            a:SetColor(Color(300, 20, 30))
            print(a:GetModel(), a:GetSkin(), a:GetMaterial(), a:GetColor(), IsColor(a:GetColor()))
            a:SetMaterial() a:SetColor()
            print(a:GetMaterial() == "", a:GetColor())
            """);

        Assert.Equal(
            [
                "nil\t0\ttrue\t255 255 255 255",
                "models/crate.mdl\t2\tmodels/wireframe\t255 20 30 255\ttrue",
                "true\t255 255 255 255",
            ],
            output);
    }

    [Fact]
    public void Names_and_key_values()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            print(a:GetName() == "", a:GetSpawnFlags())
            a:SetName("door1")
            print(a:GetName(), #ents.FindByName("DOOR1"), #ents.FindByName("door*"), #ents.FindByName(""))
            a:SetKeyValue("targetname", "door2")
            a:SetKeyValue("spawnflags", 5)
            a:AddSpawnFlags(2) a:RemoveSpawnFlags(1)
            print(a:GetName(), a:GetSpawnFlags(), a:GetKeyValues().spawnflags)
            """);

        Assert.Equal(["true\t0", "door1\t1\t0\t0", "door2\t6\t6"], output);
    }

    [Fact]
    public void Flags_are_bits()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            a:AddFlags(FL_FROZEN + FL_NOTARGET)
            a:RemoveFlags(FL_FROZEN)
            print(a:GetFlags(), a:IsFlagSet(FL_NOTARGET), a:IsFlagSet(FL_FROZEN))
            """);

        Assert.Equal(["65536\ttrue\tfalse"], output);
    }

    [Fact]
    public void Deletion_mark_cannot_be_changed_by_hand()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            a:AddFlags(FL_KILLME)
            print(a:IsMarkedForDeletion())
            a:Remove()
            a:RemoveFlags(FL_KILLME)
            print(a:IsMarkedForDeletion())
            """);

        Assert.Equal(["false", "true"], output);
    }

    [Fact]
    public void Health_kind_creator_and_creation_time()
    {
        var output = GModFixture.Output(
            """
            timer.Advance(2)
            local a = ents.Create("npc_citizen")
            a:SetMaxHealth(40) a:SetHealth(30.9)
            print(a:Health(), a:GetMaxHealth(), a:GetCreationTime())
            print(a:IsNPC(), a:IsWeapon(), a:IsVehicle(), a:IsRagdoll(), a:IsPlayer())
            print(a:GetCreator())
            a:SetCreator(player.CreateNextBot("Bob"))
            print(a:GetCreator(), pcall(a.SetCreator, a, 5))
            """);

        Assert.Equal("30\t40\t2", output[0]);
        Assert.Equal("true\tfalse\tfalse\tfalse\tfalse", output[1]);
        Assert.Equal("[NULL Entity]", output[2]);
        Assert.StartsWith("Player [1][Bob]\tfalse\t", output[3], StringComparison.Ordinal);
    }
}
