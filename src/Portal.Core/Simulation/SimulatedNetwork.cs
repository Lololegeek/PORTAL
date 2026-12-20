using Portal.GMod.Entities.Model;
using Portal.GMod.Networking.Transport;

namespace Portal.Core.Simulation;

/// <summary>Keeps the messages between a server and its clients until the simulation delivers them, in order.</summary>
internal sealed class SimulatedNetwork
{
    private List<Delivery> _pending = [];

    /// <summary>The transport of the server.</summary>
    public INetworkTransport ServerSide => new Side(this, null);

    /// <summary>Creates the transport of the client of a player.</summary>
    public INetworkTransport CreateClientSide(GamePlayer player) => new Side(this, player);

    /// <summary>Removes and returns the waiting messages.</summary>
    public IReadOnlyList<Delivery> TakePending()
    {
        var taken = _pending;
        _pending = [];
        return taken;
    }

    /// <summary>A message on its way.</summary>
    /// <param name="Player">The player on the other end, as the server knows it.</param>
    /// <param name="Message">The message.</param>
    /// <param name="IsToServer">Whether the player sent it.</param>
    internal sealed record Delivery(GamePlayer Player, NetworkMessage Message, bool IsToServer);

    private sealed class Side(SimulatedNetwork network, GamePlayer? local) : INetworkTransport
    {
        public void SendToClient(GamePlayer player, NetworkMessage message) =>
            network._pending.Add(new Delivery(player, message, IsToServer: false));

        public void SendToServer(NetworkMessage message)
        {
            if (local is not null)
            {
                network._pending.Add(new Delivery(local, message, IsToServer: true));
            }
        }
    }
}
