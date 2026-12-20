namespace Portal.GMod.Tests.Scripted;

public sealed class ClassRegistryTests
{
    private const string Setup =
        """
        scripted_ents.Register({ Type = "anim", Color = "red", Options = { a = 1, b = 2 }, Greet = function() return "parent" end }, "parent")
        scripted_ents.Register({ Type = "anim", Base = "parent", Color = "blue", Options = { b = 3 } }, "child")

        """;

    [Fact]
    public void Classes_inherit_from_their_base()
    {
        var output = GModFixture.Output(Setup +
            """
            local class = scripted_ents.Get("child")
            print(class.ClassName, class.Color, class.Greet(), class.Options.a, class.Options.b, class.Type)
            print(class.BaseClass.Color, class.BaseClass.Options.b, class.BaseClass.BaseClass.ClassName)
            print(scripted_ents.GetStored("child").Base, scripted_ents.GetStored("child").t.Greet, scripted_ents.Get("x"))
            """);

        Assert.Equal(["child\tblue\tparent\t1\t3\tanim", "red\t2\tbase_anim", "parent\tnil\tnil"], output);
    }

    [Fact]
    public void Classes_are_copies()
    {
        var output = GModFixture.Output(Setup +
            """
            scripted_ents.Get("parent").Options.a = 50
            print(scripted_ents.Get("parent").Options.a, scripted_ents.Get("child").Options.a)
            """);

        Assert.Equal(["1\t1"], output);
    }

    [Fact]
    public void Ancestors_types_and_members()
    {
        var output = GModFixture.Output(Setup +
            """
            print(scripted_ents.IsBasedOn("child", "base_entity"), scripted_ents.IsBasedOn("parent", "child"))
            print(scripted_ents.IsBasedOn("x", "parent"), scripted_ents.IsBasedOn("weapon_base", "weapon_base"))
            print(scripted_ents.GetType("child"), scripted_ents.GetType("base_point"), scripted_ents.GetType("x"))
            print(scripted_ents.GetMember("child", "Greet")(), (scripted_ents.GetMember("child", "x")))
            scripted_ents.Alias("old_name", "child")
            print(scripted_ents.Get("old_name").ClassName, scripted_ents.GetList().child.Base)
            """);

        Assert.Equal(["true\tfalse", "false\tfalse", "anim\tpoint\tnil", "parent\tnil", "child\tparent"], output);
    }

    [Fact]
    public void Spawnable_classes_are_listed()
    {
        var output = GModFixture.Output(
            """
            scripted_ents.Register({ Type = "anim", Spawnable = true, PrintName = "Printer" }, "printer")
            weapons.Register({ PrintName = "Keys" }, "keys")
            print(#scripted_ents.GetSpawnable(), list.Get("SpawnableEntities").printer.PrintName)
            print(list.Get("Weapon").keys.PrintName, #weapons.GetList(), weapons.IsBasedOn("keys", "weapon_base"))
            print(weapons.Get("keys").Primary.ClipSize, weapons.GetStored("keys").Primary)
            """);

        Assert.Equal(["1\tPrinter", "Keys\t2\ttrue", "-1\tnil"], output);
    }

    [Fact]
    public void Missing_base_and_loops_are_reported_in_the_output()
    {
        var output = GModFixture.Output(
            """
            scripted_ents.Register({ Type = "anim", Base = "missing" }, "a")
            print(scripted_ents.Get("a").ClassName)
            scripted_ents.Register({ Type = "anim", Base = "c" }, "b")
            scripted_ents.Register({ Type = "anim", Base = "b" }, "c")
            print(scripted_ents.Get("b").ClassName, scripted_ents.IsBasedOn("b", "a"))
            scripted_ents.Register({}, "d")
            """);

        Assert.Equal(
            [
                "ERROR: Trying to derive entity a from non existent missing!",
                "a",
                "ERROR: The entity c derives from itself!",
                "b\tfalse",
                "WARNING: Scripted entity d has an invalid base entity!",
            ],
            output);
    }

    [Fact]
    public void Hooks_can_refuse_or_rename_a_class()
    {
        var output = GModFixture.Output(
            """
            hook.Add("PreRegisterSENT", "x", function(class, name) if name == "bad" then return false end end)
            scripted_ents.Register({ Type = "anim" }, "bad")
            scripted_ents.Register({ Type = "anim", ClassNameOverride = "new" }, "old")
            print(scripted_ents.Get("bad"), scripted_ents.Get("old"), scripted_ents.Get("new").ClassName)
            """);

        Assert.Equal(["nil\tnil\tnew"], output);
    }

    [Fact]
    public void Registering_again_updates_existing_entities()
    {
        var output = GModFixture.Output(Setup +
            """
            local ent = ents.Create("child")
            ent.Value = 5
            scripted_ents.Register({ Type = "anim", Greet = function() return "new" end, OnReloaded = function(self) print("reloaded", self) end }, "parent")
            print(ent.Greet(), ent.Value, ent.Color)
            """);

        Assert.Equal(["reloaded\tEntity [17][child]", "new\t5\tblue"], output);
    }

    [Fact]
    public void Base_class_tables_are_shared_whatever_the_order()
    {
        var output = GModFixture.Output(
            """
            ENT = {}
            DEFINE_BASECLASS("parent")
            print(ENT.Base, BaseClass.Greet)
            ENT = nil
            scripted_ents.Register({ Type = "anim", Greet = function() return "hi" end }, "parent")
            scripted_ents.OnLoaded()
            print(BaseClass.Greet(), BaseClass.ThisClass, baseclass.Get("parent") == BaseClass)
            """);

        Assert.Equal(["parent\tnil", "hi\tparent\ttrue"], output);
    }
}
