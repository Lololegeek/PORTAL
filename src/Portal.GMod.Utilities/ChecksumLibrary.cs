using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>Provides <c>util.CRC</c>: the CRC-32 (IEEE 802.3) of a byte string, as unsigned decimal text.</summary>
public sealed class ChecksumLibrary : ILuaLibrary
{
    private const uint Polynomial = 0xEDB88320;
    private static readonly uint[] _table = CreateTable();

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Register("util.CRC", arguments =>
        {
            var text = arguments.GetString(0);
            context.Charge(text.Length / 64);
            return [ScriptValue.FromText(Compute(text).ToString(CultureInfo.InvariantCulture))];
        });
    }

    /// <summary>Computes the checksum of a byte string, whose characters are bytes.</summary>
    /// <param name="bytes">The byte string.</param>
    /// <returns>The checksum.</returns>
    public static uint Compute(string bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        var crc = uint.MaxValue;
        foreach (var character in bytes)
        {
            crc = _table[(crc ^ (byte)character) & 0xFF] ^ (crc >> 8);
        }

        return ~crc;
    }

    private static uint[] CreateTable()
    {
        var table = new uint[256];
        for (uint i = 0; i < table.Length; i++)
        {
            var value = i;
            for (var bit = 0; bit < 8; bit++)
            {
                value = (value & 1) != 0 ? (value >> 1) ^ Polynomial : value >> 1;
            }

            table[i] = value;
        }

        return table;
    }
}
