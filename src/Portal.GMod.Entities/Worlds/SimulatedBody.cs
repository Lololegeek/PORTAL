using System.Drawing;
using System.Numerics;

namespace Portal.GMod.Entities.Worlds;

/// <summary>A body that only remembers its properties.</summary>
internal sealed class SimulatedBody : IEntityBody
{
    public Vector3 Position { get; set; }

    public Vector3 Angles { get; set; }

    public string? Model { get; set; }

    public int Skin { get; set; }

    public string Material { get; set; } = string.Empty;

    public Color Color { get; set; } = Color.White;

    public void Spawn()
    {
        // Nothing is simulated.
    }

    public void Destroy()
    {
        // There is nothing to release.
    }
}
