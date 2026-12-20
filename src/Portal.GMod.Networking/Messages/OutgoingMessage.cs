using Portal.GMod.Networking.Transport;

namespace Portal.GMod.Networking.Messages;

/// <summary>A message that a script is writing.</summary>
internal sealed class OutgoingMessage
{
    /// <summary>The documented limit, without the message name.</summary>
    public const int MaxBytes = 65_533;

    /// <summary>The size of the number of the message name.</summary>
    public const int HeaderBits = 16;

    private readonly bool _isReliable;

    public OutgoingMessage(string name, int id, bool isReliable)
    {
        Name = name;
        _isReliable = isReliable;
        Writer.Write((ulong)id, HeaderBits);
    }

    /// <summary>The message name, as a byte string.</summary>
    public string Name { get; }

    public BitWriter Writer { get; } = new(HeaderBits + (MaxBytes * 8));

    public NetworkMessage Build() => new(Writer.Data, Writer.BitCount, _isReliable);
}
