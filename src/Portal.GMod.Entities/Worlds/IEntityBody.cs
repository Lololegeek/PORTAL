using System.Drawing;
using System.Numerics;

namespace Portal.GMod.Entities.Worlds;

/// <summary>The part of an entity that the game shows or simulates.</summary>
public interface IEntityBody
{
    /// <summary>The position in the map.</summary>
    Vector3 Position { get; set; }

    /// <summary>The pitch, yaw and roll in the map.</summary>
    Vector3 Angles { get; set; }

    /// <summary>The model path, or <see langword="null"/> for entities without a model.</summary>
    string? Model { get; set; }

    /// <summary>The index of the model skin.</summary>
    int Skin { get; set; }

    /// <summary>The material that replaces those of the model, or an empty string.</summary>
    string Material { get; set; }

    /// <summary>The color that tints the model.</summary>
    Color Color { get; set; }

    /// <summary>Starts simulating the entity.</summary>
    void Spawn();

    /// <summary>Removes the entity from the game. The body is not used afterwards.</summary>
    void Destroy();
}
