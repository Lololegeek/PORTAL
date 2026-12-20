using System.Numerics;
using Portal.GMod.Entities.Model;

namespace Portal.GMod.Entities.Effects;

/// <summary>The values that scripts give an effect (<c>CEffectData</c>).</summary>
public sealed class EffectData
{
    /// <summary>Where the effect is.</summary>
    public Vector3 Origin { get; set; }

    /// <summary>Where the effect starts, for effects that go from one point to another.</summary>
    public Vector3 Start { get; set; }

    /// <summary>The direction of the effect.</summary>
    public Vector3 Normal { get; set; }

    /// <summary>The angles of the effect, in degrees.</summary>
    public Vector3 Angles { get; set; }

    /// <summary>The magnitude of the effect.</summary>
    public double Magnitude { get; set; }

    /// <summary>The scale of the effect.</summary>
    public double Scale { get; set; }

    /// <summary>The radius of the effect.</summary>
    public double Radius { get; set; }

    /// <summary>The integer values, such as <c>Flags</c> or <c>Attachment</c>, by name.</summary>
    public Dictionary<string, int> Integers { get; } = new(StringComparer.Ordinal);

    /// <summary>The entity of the effect, if any.</summary>
    public GameEntity? Entity { get; set; }

    /// <summary>Copies the values, so that a dispatched effect keeps what it had when it was dispatched.</summary>
    /// <returns>The copy.</returns>
    public EffectData Clone()
    {
        var copy = new EffectData
        {
            Origin = Origin,
            Start = Start,
            Normal = Normal,
            Angles = Angles,
            Magnitude = Magnitude,
            Scale = Scale,
            Radius = Radius,
            Entity = Entity,
        };
        foreach (var (name, value) in Integers)
        {
            copy.Integers[name] = value;
        }

        return copy;
    }
}
