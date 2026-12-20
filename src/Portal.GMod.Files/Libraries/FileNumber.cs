using System.Buffers.Binary;

namespace Portal.GMod.Files.Libraries;

/// <summary>Converts Lua numbers to integers.</summary>
internal static class FileNumber
{
    private const double MaxInteger = 1L << 62;

    /// <summary>Drops the decimals. Numbers that are too large are reduced, and NaN becomes zero.</summary>
    public static long ToInteger(double number) =>
        double.IsNaN(number) ? 0 : (long)Math.Clamp(number, -MaxInteger, MaxInteger);

    /// <summary>Returns the lowest bytes of an integer, lowest first.</summary>
    public static byte[] ToBytes(double number, int count)
    {
        var bytes = new byte[sizeof(long)];
        BinaryPrimitives.WriteInt64LittleEndian(bytes, ToInteger(number));
        return bytes[..count];
    }
}
