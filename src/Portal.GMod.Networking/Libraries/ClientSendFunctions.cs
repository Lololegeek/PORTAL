using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Provides the function that sends the current message to the server.</summary>
internal sealed class ClientSendFunctions(MessageState state, INetworkTransport transport) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context) => context.Register("net.SendToServer", _ =>
    {
        transport.SendToServer(state.Finish("SendToServer"));
        return [];
    });
}
