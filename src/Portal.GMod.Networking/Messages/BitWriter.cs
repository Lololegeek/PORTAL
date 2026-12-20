namespace Portal.GMod.Networking.Messages;

/// <summary>Writes values of any number of bits, lowest bit first, as the Source engine does.</summary>
/// <param name="maxBits">The number of bits that can be written.</param>
internal sealed class BitWriter(int maxBits)
{
    private const int InitialBytes = 64;

    private byte[] _data = new byte[InitialBytes];

    /// <summary>The number of bits written.</summary>
    public int BitCount { get; private set; }

    /// <summary>Whether something did not fit. Nothing can be written after that.</summary>
    public bool HasOverflowed { get; private set; }

    public ReadOnlyMemory<byte> Data => _data.AsMemory(0, (BitCount + 7) / 8);

    /// <summary>Writes the lowest bits of a number.</summary>
    /// <param name="value">The number.</param>
    /// <param name="count">The number of bits, up to 64.</param>
    public void Write(ulong value, int count)
    {
        if (!Reserve(count))
        {
            return;
        }

        while (count > 0)
        {
            var offset = BitCount % 8;
            var written = Math.Min(8 - offset, count);
            var bits = value & ((1UL << written) - 1);
            _data[BitCount / 8] |= (byte)(bits << offset);
            value >>= written;
            count -= written;
            BitCount += written;
        }
    }

    public void WriteFlag(bool value) => Write(value ? 1UL : 0UL, 1);

    /// <summary>Writes the bytes of a Lua byte string.</summary>
    public void WriteBytes(ReadOnlySpan<char> bytes)
    {
        // Checking first avoids growing the buffer for a string that cannot fit.
        if (Reserve((long)bytes.Length * 8))
        {
            foreach (var value in bytes)
            {
                Write(value, 8);
            }
        }
    }

    private bool Reserve(long count)
    {
        if (HasOverflowed || BitCount + count > maxBits)
        {
            HasOverflowed = true;
            return false;
        }

        var required = (int)((BitCount + count + 7) / 8);
        if (required > _data.Length)
        {
            Array.Resize(ref _data, Math.Max(required, _data.Length * 2));
        }

        return true;
    }
}
