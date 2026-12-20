using System.Numerics;

namespace Portal.GMod.Networking.Messages;

/// <summary>
/// Compresses vectors of length 1 like the Source engine: 11 bits for x and for y, and only the sign of z, which
/// is computed from the others.
/// </summary>
internal static class NormalCodec
{
    private const int FractionBits = 11;
    private const int Denominator = (1 << FractionBits) - 1;
    private const float Resolution = 1f / Denominator;

    public static void Write(BitWriter writer, Vector3 value)
    {
        var hasX = Math.Abs(value.X) >= Resolution;
        var hasY = Math.Abs(value.Y) >= Resolution;
        writer.WriteFlag(hasX);
        writer.WriteFlag(hasY);
        if (hasX)
        {
            WriteComponent(writer, value.X);
        }

        if (hasY)
        {
            WriteComponent(writer, value.Y);
        }

        writer.WriteFlag(value.Z <= -Resolution);
    }

    public static Vector3 Read(BitReader reader)
    {
        var hasX = reader.ReadFlag();
        var hasY = reader.ReadFlag();
        var x = hasX ? ReadComponent(reader) : 0;
        var y = hasY ? ReadComponent(reader) : 0;
        var z = MathF.Sqrt(Math.Max(0, 1 - (x * x) - (y * y)));
        return new Vector3(x, y, reader.ReadFlag() ? -z : z);
    }

    private static void WriteComponent(BitWriter writer, float value)
    {
        writer.WriteFlag(value < 0);
        writer.Write((ulong)Math.Min(Math.Abs(value) * Denominator, Denominator), FractionBits);
    }

    private static float ReadComponent(BitReader reader)
    {
        var isNegative = reader.ReadFlag();
        reader.TryRead(FractionBits, out var fraction);
        return isNegative ? -(fraction * Resolution) : fraction * Resolution;
    }
}
