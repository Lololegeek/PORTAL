using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Entities;

public sealed class EntityBasicsTests
{
    [Theory]
    [InlineData("NULL", "[NULL Entity]")]
    [InlineData("IsValid(NULL), NULL:IsValid(), NULL:EntIndex(), NULL:GetTable()", "false false 0 nil")]
    [InlineData("NULL:IsPlayer(), NULL:IsWorld(), NULL:IsVehicle()", "false false false")]
    [InlineData("type(NULL), TypeID(NULL), isentity(NULL), istable(NULL)", "Entity 9 true false")]
    [InlineData("game.GetWorld(), game.GetWorld():IsWorld(), IsValid(game.GetWorld())", "Entity [0][worldspawn] true false")]
    [InlineData("Entity(0) == game.GetWorld(), Entity(500) == NULL, Entity(-1) == NULL", "true true true")]
    [InlineData("NULL == nil, NULL == Vector()", "false false")]
    [InlineData("game.GetMap(), game.MaxPlayers(), game.SinglePlayer(), game.IsDedicated()", "gm_construct 16 false true")]
    public void Evaluates_to(string expression, string expected)
    {
        Assert.Equal(expected, GModFixture.Evaluate(expression));
    }

    [Fact]
    public void Entities_start_after_the_player_slots()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("prop_physics"), ents.Create("prop_dynamic")
            print(a, b:EntIndex(), b:GetClass(), Entity(17) == a, a == b)
            print(type(a), isentity(a), IsValid(a), b:GetCreationID() - a:GetCreationID())
            """);

        Assert.Equal(["Entity [17][prop_physics]\t18\tprop_dynamic\ttrue\tfalse", "Entity\ttrue\ttrue\t1"], output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("player")]
    [InlineData("worldspawn")]
    public void Classes_that_scripts_cannot_create_give_null(string className)
    {
        Assert.Equal("true", GModFixture.Evaluate($"ents.Create('{className}') == NULL"));
    }

    [Fact]
    public void Entities_store_the_values_of_scripts()
    {
        var output = GModFixture.Output(
            """
            local a = ents.Create("prop_physics")
            a.price = 5
            a[1] = "one"
            print(a.price, a[1], a:GetTable().price, a.missing, Entity(17).price)
            a:SetVar("x", false)
            print(a:GetVar("x", 1), a:GetVar("y", 2))
            NULL.price = 5
            print(NULL.price)
            local prices = { [a] = 3 }
            print(prices[Entity(17)])
            """);

        Assert.Equal(["5\tone\t5\tnil\t5", "false\t2", "nil", "3"], output);
    }

    [Fact]
    public void Scripts_extend_every_entity_through_the_metatable()
    {
        var output = GModFixture.Output(
            """
            local meta = FindMetaTable("Entity")
            function meta:Describe() return "a " .. self:GetClass() end
            print(ents.Create("prop_physics"):Describe(), player.CreateNextBot("Bob"):Describe())
            FindMetaTable("Player").Describe = function() return "someone" end
            print(Entity(1):Describe(), Entity(17):Describe())
            """);

        Assert.Equal(["a prop_physics\ta player", "someone\ta prop_physics"], output);
    }

    [Fact]
    public void Owner_field_is_an_alias_of_the_owner()
    {
        var output = GModFixture.Output(
            """
            local a, b = ents.Create("prop_physics"), ents.Create("prop_physics")
            print(a.Owner, a:GetOwner())
            a:SetOwner(b)
            print(a.Owner == b, a:GetOwner() == b)
            a.Owner = "me"
            print(a.Owner)
            a:SetOwner(nil)
            print(a:GetOwner())
            """);

        Assert.Equal(["[NULL Entity]\t[NULL Entity]", "true\ttrue", "me", "[NULL Entity]"], output);
    }

    [Theory]
    [InlineData("NULL:GetPos()", "Tried to use a NULL entity!")]
    [InlineData("Entity(0).GetPos(5)", "bad argument #1 to 'GetPos' (Entity expected, got number)")]
    [InlineData("FindMetaTable('Player').Nick(Entity(0))", "bad argument #1 to 'Nick' (Player expected, got userdata)")]
    [InlineData("Entity(0):SetPos(5)", "bad argument #2 to 'SetPos' (Vector expected, got number)")]
    public void Misuse_is_an_error(string expression, string message)
    {
        using var fixture = new GModFixture();

        var error = fixture.Run(expression).Error;

        Assert.Equal(LuaErrorKind.Runtime, error?.Kind);
        Assert.Contains(message, error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Engine_functions_are_explicit_compatibility_errors()
    {
        using var fixture = new GModFixture();

        var error = fixture.Run("ents.Create('prop_physics'):GetPhysicsObject()").Error;

        Assert.Equal(LuaErrorKind.UnsupportedApi, error?.Kind);
        Assert.Contains("Entity:GetPhysicsObject", error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Creating_too_many_entities_gives_null()
    {
        var output = GModFixture.Output(
            """
            local count = 0
            while ents.Create("info_target") != NULL do count = count + 1 end
            print(count, ents.GetCount(true))
            """);

        // The capacity minus the map and the player slots.
        Assert.Equal(["8159\t8160"], output);
    }

    [Fact]
    public void Server_functions_do_not_exist_on_the_client()
    {
        using var fixture = new GModFixture(new() { Realm = ScriptRealm.Client });

        var output = fixture.Run(
            "local meta = FindMetaTable('Player') print(ents.Create, meta.Kick, meta.SetUserGroup, meta.Nick != nil)")
            .ThrowIfFailed().Output;

        Assert.Equal(["nil\tnil\tnil\ttrue"], output);
    }
}
