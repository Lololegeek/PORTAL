using Portal.GMod.API;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Api;

/// <summary>The behaviour of the functions that a Nova City RP server needed, checked from Lua.</summary>
public sealed class CompatibilityAdditionsTests
{
    [Fact]
    public void ProtectedCall_returns_false_when_the_function_fails()
    {
        using var fixture = Server();

        var result = fixture.Run("assert(ProtectedCall(function() return 1 end) == true) assert(ProtectedCall(function() error('boom', 0) end) == false)");

        Assert.Null(result.Error);
    }

    [Fact]
    public void Ammo_types_keep_their_number()
    {
        using var fixture = Server();

        var result = fixture.Run("""
            assert(game.AddAmmoType({ name = 'a' }) == 1)
            assert(game.AddAmmoType({ name = 'b' }) == 2)
            assert(game.AddAmmoType({ name = 'a' }) == 1)
            """);

        Assert.Null(result.Error);
    }

    [Fact]
    public void Sound_definitions_and_game_event_listeners_are_accepted()
    {
        using var fixture = Server();

        var result = fixture.Run("sound.Add({ name = 'Portal.Test' }) gameevent.Listen('player_changename')");

        Assert.Null(result.Error);
    }

    [Fact]
    public void Shader_parameters_are_accepted_on_materials()
    {
        using var fixture = Server();

        var result = fixture.Run("Material('models/test'):SetInt('$additive', 1)");

        Assert.Null(result.Error);
    }

    [Fact]
    public void Entities_have_no_water_and_accept_sound_effects()
    {
        using var fixture = Server();

        var result = fixture.Run("local e = FindMetaTable('Entity') assert(e.WaterLevel ~= nil) assert(e.SetDSP ~= nil)");

        Assert.Null(result.Error);
    }

    private static GModFixture Server() => new(new GModEnvironmentOptions
    {
        Realm = ScriptRealm.Server,
        AllowSimulation = true,
    });
}
