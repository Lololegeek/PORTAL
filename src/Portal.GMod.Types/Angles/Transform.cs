using System.Numerics;

namespace Portal.GMod.Types.Angles;

/// <summary>A coordinate system, or a position and angles inside one.</summary>
/// <param name="Position">The origin.</param>
/// <param name="Angles">The pitch, yaw and roll.</param>
public readonly record struct Transform(Vector3 Position, Vector3 Angles)
{
    /// <summary>Converts a transform relative to this one into an absolute one.</summary>
    /// <param name="local">The relative transform.</param>
    public Transform ToWorld(Transform local)
    {
        var axes = AngleMath.ToBasis(Angles);
        var basis = AngleMath.ToBasis(local.Angles);
        return new Transform(
            Position + ToWorldDirection(axes, local.Position),
            ToAngles(
                ToWorldDirection(axes, basis.Forward),
                ToWorldDirection(axes, basis.Left),
                ToWorldDirection(axes, basis.Up)));
    }

    /// <summary>Converts an absolute transform into one relative to this one.</summary>
    /// <param name="world">The absolute transform.</param>
    public Transform ToLocal(Transform world)
    {
        var axes = AngleMath.ToBasis(Angles);
        var basis = AngleMath.ToBasis(world.Angles);
        return new Transform(
            ToLocalDirection(axes, world.Position - Position),
            ToAngles(
                ToLocalDirection(axes, basis.Forward),
                ToLocalDirection(axes, basis.Left),
                ToLocalDirection(axes, basis.Up)));
    }

    private static Vector3 ToWorldDirection(Basis axes, Vector3 direction) =>
        (axes.Forward * direction.X) + (axes.Left * direction.Y) + (axes.Up * direction.Z);

    private static Vector3 ToLocalDirection(Basis axes, Vector3 direction) => new(
        Vector3.Dot(axes.Forward, direction),
        Vector3.Dot(axes.Left, direction),
        Vector3.Dot(axes.Up, direction));

    /// <summary>Adding zero turns negative zeros into positive ones, which scripts could otherwise print.</summary>
    private static Vector3 ToAngles(Vector3 forward, Vector3 left, Vector3 up) =>
        AngleMath.FromBasis(new Basis(forward, left, up)) + Vector3.Zero;
}
