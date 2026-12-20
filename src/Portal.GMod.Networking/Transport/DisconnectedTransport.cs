using Portal.GMod.Entities.Model;

namespace Portal.GMod.Networking.Transport;

/// <summary>Drops every message, for a runtime that has nobody to talk to.</summary>
public sealed class DisconnectedTransport : INetworkTransport
{
    /// <inheritdoc />
    public void SendToClient(GamePlayer player, NetworkMessage message)
    {
    }

    /// <inheritdoc />
    public void SendToServer(NetworkMessage message)
    {
    }
}
