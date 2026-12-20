using Portal.GMod.Entities.Model;

namespace Portal.GMod.Networking.Transport;

/// <summary>
/// Carries messages to the other side, which passes them to <see cref="NetworkEndpoint.Receive"/>. The methods run
/// in the middle of a script, so they must not call Lua code.
/// </summary>
public interface INetworkTransport
{
    /// <summary>Sends a message from the server to a player. Bots receive none.</summary>
    /// <param name="player">The player.</param>
    /// <param name="message">The message.</param>
    void SendToClient(GamePlayer player, NetworkMessage message);

    /// <summary>Sends a message from the client to the server.</summary>
    /// <param name="message">The message.</param>
    void SendToServer(NetworkMessage message);
}
