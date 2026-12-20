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

    /// <inheritdoc />
    public int RenderMode { get; set; }

    /// <summary>The simulated world has no models: body groups keep any value.</summary>
    private readonly Dictionary<int, int> _bodygroups = [];

    /// <inheritdoc />
    public int GetBodygroup(int group) => _bodygroups.GetValueOrDefault(group);

    /// <inheritdoc />
    public void SetBodygroup(int group, int subModel) => _bodygroups[group] = subModel;

    /// <inheritdoc />
    public int RenderFx { get; set; }

    public void Spawn()
    {
        // Nothing is simulated.
    }

    public void Destroy()
    {
        // There is nothing to release.
    }
}
