namespace Portal.GMod.Tests.Entities;

public sealed class EntitySearchTests
{
    [Theory]
    [InlineData("prop_physics", "prop_physics")]
    [InlineData("PROP_*", "prop_physics prop_dynamic")]
    [InlineData("*p*s", "prop_physics")]
    [InlineData("*", "worldspawn prop_physics prop_dynamic info_target")]
    [InlineData("prop", "")]
    [InlineData("prop_physics*physics", "")]
    [InlineData("i*_*t", "info_target")]
    public void Classes_can_contain_wildcards(string pattern, string expected)
    {
        var output = GModFixture.Output(
            $$"""
            for _, class in ipairs({ "prop_physics", "prop_dynamic", "info_target" }) do ents.Create(class) end
            local names = {}
            for _, ent in ipairs(ents.FindByClass("{{pattern}}")) do table.insert(names, ent:GetClass()) end
            print(table.concat(names, " "))
            """);

        Assert.Equal([expected], output);
    }

    [Fact]
    public void Finds_by_place_model_and_parent()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("a"), ents.Create("b")
            a:SetPos(Vector(10, 0, 0)) b:SetPos(Vector(0, 30, 0))
            b:SetModel("models/crate.mdl")
            print(#ents.FindInSphere(Vector(), 10), #ents.FindInSphere(Vector(), 30), #ents.FindInSphere(Vector(), 9))
            print(#ents.FindInBox(Vector(50, 50, 50), Vector(5, -5, -5)), #ents.FindByModel("*crate*"))
            print(ents.FindByClassAndParent("b", a), (ents.FindByClassAndParent("b", NULL)))
            b:SetParent(a)
            print(ents.FindByClassAndParent("b", a)[1] == b)
            """);

        Assert.Equal(["1\t2\t0", "1\t1", "nil\tnil", "true"], output);
    }

    [Fact]
    public void Iterator_visits_entities_by_index()
    {
        var output = GModFixture.Output(
            """
            ents.Create("a") player.CreateNextBot("Bob")
            local n = 0
            for _, ent in ents.Iterator() do
                if ent:GetClass() ~= "predicted_viewmodel" then n = n + 1 print(n, ent:GetClass()) end
            end
            local a = ents.FindByClass("a")[1]
            print(a:GetClass(), ents.GetByIndex(a:EntIndex()) == a)
            """);

        // The three view models of the player are skipped: they only exist to hold the hands and weapons.
        Assert.Equal(
            ["1\tworldspawn", "2\tplayer", "3\ta", "a\ttrue"],
            output);
    }
}
