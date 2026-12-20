using System.Numerics;
using Portal.GMod.Entities.Effects;

namespace Portal.GMod.Tests.Effects;

public sealed class EffectDataTests
{
    [Fact]
    public void Dispatched_effects_keep_the_values_they_had()
    {
        using var fixture = new GModFixture();

        fixture.Run(
            """
            local data = EffectData()
            data:SetOrigin(Vector(1, 2, 3))
            data:SetMagnitude(2)
            data:SetFlags(5)
            util.Effect("Sparks", data)
            data:SetMagnitude(9)
            util.Effect("Sparks", data)
            """).ThrowIfFailed();

        var effects = fixture.Environment.DispatchedEffects;
        Assert.Equal(2, effects.Count);
        Assert.Equal("Sparks", effects[0].Name);
        Assert.Equal(new Vector3(1, 2, 3), effects[0].Data.Origin);
        Assert.Equal(2.0, effects[0].Data.Magnitude);
        Assert.Equal(5, effects[0].Data.Integers["Flags"]);
        Assert.Equal(9.0, effects[1].Data.Magnitude);
    }
}
