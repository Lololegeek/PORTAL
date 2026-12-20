using System.Numerics;

namespace Portal.GMod.Networking.Messages;

/// <summary>
/// Compresses vectors like the Source engine: 14 bits for the integer part of each component and 5 bits for its
/// fraction. Components that are zero only take one bit.
/// </summary>
internal static class VectorCodec
{
    private const int IntegerBits = 14;
    private const int FractionBits = 5;
    private const int Denominator = 1 << FractionBits;
    private const float Resolution = 1f / Denominator;

    public static void Write(BitWriter writer, Vector3 value)
    {
        // Infinite numbers have no integer part.
        for (var i = 0; i < 3; i++)
        {
            value[i] = float.IsFinite(value[i]) ? value[i] : 0;
            writer.WriteFlag(Math.Abs(value[i]) >= Resolution);
        }

        for (var i = 0; i < 3; i++)
        {
            if (Math.Abs(value[i]) >= Resolution)
            {
                WriteComponent(writer, value[i]);
            }
        }
    }

    public static Vector3 Read(BitReader reader)
    {
        var isPresent = (reader.ReadFlag(), reader.ReadFlag(), reader.ReadFlag());
        return new Vector3(
            isPresent.Item1 ? ReadComponent(reader) : 0,
            isPresent.Item2 ? ReadComponent(reader) : 0,
            isPresent.Item3 ? ReadComponent(reader) : 0);
    }

    private static void WriteComponent(BitWriter writer, float value)
    {
        var scaled = (Int128)(Math.Abs((double)value) * Denominator);
        var integer = scaled / Denominator;
        var fraction = (ulong)(scaled % Denominator);
        writer.WriteFlag(integer != 0);
        writer.WriteFlag(fraction != 0);
        writer.WriteFlag(value < 0);
        if (integer != 0)
        {
            // The bits that do not fit are lost, as in the engine.
            writer.Write((ulong)((integer - 1) % (1 << IntegerBits)), IntegerBits);
        }

        if (fraction != 0)
        {
            writer.Write(fraction, FractionBits);
        }
    }

    private static float ReadComponent(BitReader reader)
    {
        var hasInteger = reader.ReadFlag();
        var hasFraction = reader.ReadFlag();
        if (!hasInteger && !hasFraction)
        {
            return 0;
        }

        var isNegative = reader.ReadFlag();
        var value = hasInteger && reader.TryRead(IntegerBits, out var integer) ? integer + 1 : 0f;
        if (hasFraction && reader.TryRead(FractionBits, out var fraction))
        {
            value += fraction * Resolution;
        }

        return isNegative ? -value : value;
    }
}
