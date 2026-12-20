namespace Portal.GMod.Tests.Entities;

public sealed class EntityTransformTests
{
    private const string Setup =
        """
        local parent, child = ents.Create("a"), ents.Create("b")
        parent:SetPos(Vector(100, 0, 0)) parent:SetAngles(Angle(0, 90, 0))
        child:SetPos(Vector(100, 10, 0))
        child:SetParent(parent)

        """;

    [Fact]
    public void Positions_are_copied()
    {
        var output = GModFixture.Output(
            """
            local a, position = ents.Create("a"), Vector(1, 2, 3)
            a:SetPos(position)
            position.x = 50
            a:GetPos().y = 50
            print(a:GetPos(), a:GetAngles())
            """);

        Assert.Equal(["1.000000 2.000000 3.000000\t0.000 0.000 0.000"], output);
    }

    [Fact]
    public void Directions_follow_the_angles()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            a:SetAngles(Angle(0, 90, 0))
            local function show(v) return math.Round(v.x) + 0, math.Round(v.y) + 0, math.Round(v.z) + 0 end
            print(show(a:GetForward())) print(show(a:GetRight())) print(show(a:GetUp()))
            """);

        Assert.Equal(["0\t1\t0", "1\t0\t0", "0\t0\t1"], output);
    }

    [Fact]
    public void Attaching_an_entity_does_not_move_it()
    {
        Assert.Equal(
            ["100.000000 10.000000 0.000000", "0.000 0.000 0.000\t0.000 -90.000 0.000", "true\t1\ttrue"],
            GModFixture.Output(Setup +
                """
                print(child:GetPos())
                print(child:GetAngles(), child:GetLocalAngles())
                print(child:GetParent() == parent, #parent:GetChildren(), parent:GetChildren()[1] == child)
                """));
    }

    [Fact]
    public void Attached_entities_follow_their_parent()
    {
        Assert.Equal(
            ["true", "true", "true"],
            GModFixture.Output(Setup +
                """
                parent:SetPos(Vector(0, 0, 50))
                print(child:GetPos():IsEqualTol(Vector(0, 10, 50), 0.001))
                parent:SetAngles(Angle(0, 0, 0))
                print(child:GetPos():IsEqualTol(Vector(10, 0, 50), 0.001))
                child:SetParent(nil)
                parent:SetPos(Vector(0, 0, 0))
                print(child:GetPos():IsEqualTol(Vector(10, 0, 50), 0.001))
                """));
    }

    [Fact]
    public void Local_coordinates_are_relative_to_the_parent()
    {
        Assert.Equal(
            ["true", "true", "true"],
            GModFixture.Output(Setup +
                """
                print(child:GetLocalPos():IsEqualTol(Vector(10, 0, 0), 0.001))
                child:SetLocalPos(Vector(0, 5, 0))
                print(child:GetPos():IsEqualTol(Vector(95, 0, 0), 0.001))
                child:SetLocalAngles(Angle(0, 10, 0))
                print(child:GetAngles():IsEqualTol(Angle(0, 100, 0), 0.001))
                """));
    }

    [Fact]
    public void An_entity_cannot_be_its_own_ancestor()
    {
        using var fixture = new GModFixture();

        Assert.False(fixture.Run(Setup + "parent:SetParent(child)").IsSuccess);
        Assert.False(fixture.Run(Setup + "parent:SetParent(parent)").IsSuccess);
    }

    [Fact]
    public void The_map_cannot_be_a_parent()
    {
        Assert.Equal(
            ["[NULL Entity]\t[NULL Entity]"],
            GModFixture.Output(
                """
                local a = ents.Create("a")
                a:SetParent(game.GetWorld())
                game.GetWorld():SetParent(a)
                print(a:GetParent(), game.GetWorld():GetParent())
                """));
    }

    [Fact]
    public void Coordinates_convert_both_ways()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("a")
            a:SetPos(Vector(10, 20, 30)) a:SetAngles(Angle(20, 60, 15))
            local pos, ang = Vector(3, -4, 5), Angle(10, 170, -30)
            print(a:WorldToLocal(a:LocalToWorld(pos)):IsEqualTol(pos, 0.001))
            print(a:WorldToLocalAngles(a:LocalToWorldAngles(ang)):IsEqualTol(ang, 0.01))
            local worldPos, worldAng = LocalToWorld(pos, ang, a:GetPos(), a:GetAngles())
            print(worldPos == a:LocalToWorld(pos), worldAng == a:LocalToWorldAngles(ang))
            local localPos, localAng = WorldToLocal(worldPos, worldAng, a:GetPos(), a:GetAngles())
            print(localPos:IsEqualTol(pos, 0.001), localAng:IsEqualTol(ang, 0.01))
            print(LocalToWorld(Vector(1, 0, 0), Angle(), Vector(0, 0, 5), Angle(0, 0, 0)))
            """);

        Assert.Equal(
            ["true", "true", "true\ttrue", "true\ttrue", "1.000000 0.000000 5.000000\t0.000 0.000 0.000"],
            output);
    }
}
