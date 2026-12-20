using Portal.GMod.Networking.Messages;

namespace Portal.GMod.Networking.UserMessages;

/// <summary>The values of a user message that arrived, after its name.</summary>
internal sealed class UserMessageReader(ReadOnlyMemory<byte> data, int bitCount, int start)
{
    public BitReader Reader { get; private set; } = Create(data, bitCount, start);

    /// <summary>Goes back to the first value.</summary>
    public void Reset() => Reader = Create(data, bitCount, start);

    private static BitReader Create(ReadOnlyMemory<byte> data, int bitCount, int start)
    {
        var reader = new BitReader(data, bitCount);
        reader.TryRead(start, out _);
        return reader;
    }
}
