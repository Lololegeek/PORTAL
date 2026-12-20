namespace Portal.GMod.Networking.Messages;

/// <summary>Reads what <see cref="BitWriter"/> wrote. After a failed read, nothing is left.</summary>
/// <param name="data">The bytes.</param>
/// <param name="bitCount">The number of bits used in the data.</param>
internal sealed class BitReader(ReadOnlyMemory<byte> data, int bitCount)
{
    private int _position;

    /// <summary>The number of bits that were not read yet.</summary>
    public int BitsLeft => bitCount - _position;

    /// <summary>Reads a number.</summary>
    /// <param name="count">The number of bits, up to 64.</param>
    /// <param name="value">The number, or 0.</param>
    /// <returns>Whether there were enough bits.</returns>
    public bool TryRead(int count, out ulong value)
    {
        value = 0;
        if (count > BitsLeft)
        {
            _position = bitCount;
            return false;
        }

        var span = data.Span;
        for (var done = 0; done < count;)
        {
            var offset = _position % 8;
            var read = Math.Min(8 - offset, count - done);
            var bits = ((ulong)span[_position / 8] >> offset) & ((1UL << read) - 1);
            value |= bits << done;
            done += read;
            _position += read;
        }

        return true;
    }

    /// <summary>Reads a flag, which is off when there is nothing left.</summary>
    public bool ReadFlag() => TryRead(1, out var value) && value != 0;
}
