using Portal.GMod.Entities.Model;
using Portal.GMod.Networking.Transport;

namespace Portal.GMod.Tests.Networking;

/// <summary>Keeps the messages that a runtime sends.</summary>
internal sealed class RecordingTransport : INetworkTransport
{
    public List<(GamePlayer? Player, NetworkMessage Message)> Sent { get; } = [];

    public void SendToClient(GamePlayer player, NetworkMessage message) => Sent.Add((player, message));

    public void SendToServer(NetworkMessage message) => Sent.Add((null, message));
}
