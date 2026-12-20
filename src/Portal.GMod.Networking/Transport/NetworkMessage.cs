namespace Portal.GMod.Networking.Transport;

/// <summary>A message between a server and a client.</summary>
/// <param name="Data">The bytes, starting with the number of the message name on 16 bits, or with the name of a user message.</param>
/// <param name="BitCount">The number of bits used in the data.</param>
/// <param name="IsReliable">Whether the message must arrive.</param>
/// <param name="Channel">How the other side reads it.</param>
public sealed record NetworkMessage(
    ReadOnlyMemory<byte> Data,
    int BitCount,
    bool IsReliable,
    NetworkChannel Channel = NetworkChannel.Net);
