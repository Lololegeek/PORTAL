namespace Portal.GMod.Tests.Entities;

public sealed class NetworkVariableTests
{
    [Theory]
    [InlineData("NW")]
    [InlineData("NW2")]
    public void Each_type_has_a_default(string prefix)
    {
        var output = GModFixture.Output(
            $"""
            local a = ents.Create("a")
            print(a:Get{prefix}Int("x"), a:Get{prefix}Float("x"), a:Get{prefix}String("x") == "", a:Get{prefix}Bool("x"))
            print(a:Get{prefix}Vector("x"), a:Get{prefix}Angle("x"), a:Get{prefix}Entity("x"))
            print(a:Get{prefix}Int("x", 5), a:Get{prefix}String("x", false), a:Get{prefix}Entity("x", "none"))
            """);

        Assert.Equal(
            ["0\t0\ttrue\tfalse", "0.000000 0.000000 0.000000\t0.000 0.000 0.000\t[NULL Entity]", "5\tfalse\tnone"],
            output);
    }

    [Fact]
    public void Values_are_kept_as_copies()
    {
        var output = GModFixture.Output(
            """
            local a, position = ents.Create("a"), Vector(1, 2, 3)
            a:SetNWVector("v", position) a:SetNWFloat("f", 1.5) a:SetNWString("s", 12) a:SetNWBool("b", true)
            a:SetNWEntity("e", a)
            position.x = 9
            a:GetNWVector("v").y = 9
            print(a:GetNWVector("v"), a:GetNWInt("f"), type(a:GetNWString("s")), a:GetNWBool("b"), a:GetNWEntity("e") == a)
            print(a:GetNW2Float("f"), a:GetNWString("f", "other type"), table.Count(a:GetNWVarTable()))
            """);

        Assert.Equal(["1.000000 2.000000 3.000000\t1.5\tstring\ttrue\ttrue", "0\tother type\t5"], output);
    }

    [Fact]
    public void Removed_entities_become_null()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("a"), ents.Create("b")
            a:SetNWEntity("e", b)
            b:Remove()
            timer.Advance(1)
            print(a:GetNWEntity("e"), a:GetNWEntity("e") == NULL)
            """);

        Assert.Equal(["[NULL Entity]\ttrue"], output);
    }

    [Fact]
    public void Proxies_run_when_a_value_changes()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            local function proxy(ent, name, old, new) print(ent == a, name, old, new) end
            a:SetNWVarProxy("x", proxy)
            print(a:GetNWVarProxy("x") == proxy, a:GetNW2VarProxy("x"))
            a:SetNWInt("x", 1) a:SetNWInt("x", 1) a:SetNWInt("y", 1)
            a:SetNWVector("x", Vector()) a:SetNWVector("x", Vector())
            """);

        Assert.Equal(["true\tnil", "true\tx\tnil\t1", "true\tx\t1\t0.000000 0.000000 0.000000"], output);
    }

    [Fact]
    public void Global_variables_belong_to_the_server()
    {
        var output = GModFixture.Output(
            """
            SetGlobalInt("round", 3) SetGlobal2String("name", "x") SetGlobalVar("any", Vector(1, 1, 1))
            print(GetGlobalInt("round"), GetGlobal2Int("round", -1), GetGlobal2String("name"), GetGlobalVector("any"))
            SetGlobalVar("any", nil)
            print(GetGlobalVar("any"), GetGlobalVar("any", 5), pcall(SetGlobalVar, "any", {}))
            """);

        Assert.Equal("3\t-1\tx\t1.000000 1.000000 1.000000", output[0]);
        Assert.StartsWith("nil\t5\tfalse\t", output[1], StringComparison.Ordinal);
    }
}
