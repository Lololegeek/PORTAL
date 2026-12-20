using System.Numerics;

namespace Portal.GMod.Types.Angles;

/// <summary>
/// Converts between angles and directions with the conventions of the Source engine: X is forward, Y is left,
/// Z is up, and a positive pitch looks down.
/// </summary>
public static class AngleMath
{
    private const double DegreesToRadians = Math.PI / 180;

    /// <summary>Below this horizontal length, a direction is considered vertical.</summary>
    private const double VerticalThreshold = 0.001;

    /// <summary>Computes the axes of an angle.</summary>
    /// <param name="angle">The pitch, yaw and roll.</param>
    public static Basis ToBasis(Vector3 angle)
    {
        var (sinPitch, cosPitch) = Math.SinCos(angle.X * DegreesToRadians);
        var (sinYaw, cosYaw) = Math.SinCos(angle.Y * DegreesToRadians);
        var (sinRoll, cosRoll) = Math.SinCos(angle.Z * DegreesToRadians);

        return new Basis(
            ToVector(cosPitch * cosYaw, cosPitch * sinYaw, -sinPitch),
            ToVector(
                (sinRoll * sinPitch * cosYaw) - (cosRoll * sinYaw),
                (sinRoll * sinPitch * sinYaw) + (cosRoll * cosYaw),
                sinRoll * cosPitch),
            ToVector(
                (cosRoll * sinPitch * cosYaw) + (sinRoll * sinYaw),
                (cosRoll * sinPitch * sinYaw) - (sinRoll * cosYaw),
                cosRoll * cosPitch));
    }

    /// <summary>Computes the angle whose axes are given.</summary>
    /// <param name="basis">Three perpendicular unit vectors.</param>
    public static Vector3 FromBasis(Basis basis)
    {
        var horizontal = GetHorizontalLength(basis.Forward);
        var pitch = ToDegrees(Math.Atan2(-basis.Forward.Z, horizontal));
        return horizontal > VerticalThreshold
            ? ToVector(
                pitch,
                ToDegrees(Math.Atan2(basis.Forward.Y, basis.Forward.X)),
                ToDegrees(Math.Atan2(basis.Left.Z, basis.Up.Z)))
            : ToVector(pitch, ToDegrees(Math.Atan2(-basis.Left.X, basis.Left.Y)), 0);
    }

    /// <summary>Computes the angle that looks along a direction, without roll. Components are in [0, 360).</summary>
    /// <param name="direction">The direction, of any length.</param>
    public static Vector3 FromDirection(Vector3 direction)
    {
        if (direction.X == 0 && direction.Y == 0)
        {
            return new Vector3(direction.Z > 0 ? 270 : 90, 0, 0);
        }

        return ToVector(
            ToPositiveDegrees(Math.Atan2(-direction.Z, GetHorizontalLength(direction))),
            ToPositiveDegrees(Math.Atan2(direction.Y, direction.X)),
            0);
    }

    /// <summary>Computes the angle that looks along a direction with a given side up.</summary>
    /// <param name="direction">The direction, of any length.</param>
    /// <param name="up">The direction to keep up.</param>
    public static Vector3 FromDirection(Vector3 direction, Vector3 up)
    {
        var forward = NormalizeOrZero(direction);
        var left = NormalizeOrZero(Vector3.Cross(up, forward));
        return FromBasis(new Basis(forward, left, Vector3.Cross(forward, left)));
    }

    /// <summary>Rotates an angle around an axis, counterclockwise when the axis points to the viewer.</summary>
    /// <param name="angle">The pitch, yaw and roll.</param>
    /// <param name="axis">The axis, of any length. A zero axis changes nothing.</param>
    /// <param name="degrees">The rotation.</param>
    public static Vector3 RotateAroundAxis(Vector3 angle, Vector3 axis, double degrees)
    {
        var unitAxis = NormalizeOrZero(axis);
        if (unitAxis == Vector3.Zero)
        {
            return angle;
        }

        var rotation = Quaternion.CreateFromAxisAngle(unitAxis, (float)(degrees * DegreesToRadians));
        var basis = ToBasis(angle);
        return FromBasis(new Basis(
            Vector3.Transform(basis.Forward, rotation),
            Vector3.Transform(basis.Left, rotation),
            Vector3.Transform(basis.Up, rotation)));
    }

    /// <summary>Rotates a vector from the local space of an angle to world space.</summary>
    /// <param name="vector">The vector.</param>
    /// <param name="angle">The pitch, yaw and roll.</param>
    public static Vector3 Rotate(Vector3 vector, Vector3 angle)
    {
        var basis = ToBasis(angle);
        return (basis.Forward * vector.X) + (basis.Left * vector.Y) + (basis.Up * vector.Z);
    }

    /// <summary>Brings each component into [-180, 180).</summary>
    /// <param name="angle">The pitch, yaw and roll.</param>
    public static Vector3 Normalize(Vector3 angle) =>
        new(NormalizeDegrees(angle.X), NormalizeDegrees(angle.Y), NormalizeDegrees(angle.Z));

    /// <summary>Interpolates along the shortest path of each component.</summary>
    /// <param name="fraction">0 for the start, 1 for the end.</param>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    public static Vector3 Lerp(float fraction, Vector3 from, Vector3 to) =>
        Normalize(from + (Normalize(to - from) * fraction));

    /// <summary>Scales a vector to unit length. The zero vector stays zero.</summary>
    /// <param name="vector">The vector.</param>
    public static Vector3 NormalizeOrZero(Vector3 vector)
    {
        var length = vector.Length();
        return length == 0 ? Vector3.Zero : vector / length;
    }

    private static float NormalizeDegrees(float degrees)
    {
        var remainder = (degrees + 180d) % 360;
        return (float)((remainder < 0 ? remainder + 360 : remainder) - 180);
    }

    private static double GetHorizontalLength(Vector3 vector) => new Vector2(vector.X, vector.Y).Length();

    private static double ToDegrees(double radians) => radians / DegreesToRadians;

    private static double ToPositiveDegrees(double radians)
    {
        var degrees = ToDegrees(radians);
        return degrees < 0 ? degrees + 360 : degrees;
    }

    private static Vector3 ToVector(double x, double y, double z) => new((float)x, (float)y, (float)z);
}
