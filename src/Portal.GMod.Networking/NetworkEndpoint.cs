using Portal.GMod.Entities.Model;
using Portal.GMod.Hooks;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.GMod.Networking.UserMessages;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking;

/// <summary>Hands the messages that arrive to the functions scripts registered with <c>net.Receive</c>.</summary>
public sealed class NetworkEndpoint
{
    private readonly MessageState _state;
    private readonly EngineEvents _events;
    private readonly UserMessageReaderType? _userMessages;

    internal NetworkEndpoint(MessageState state, EngineEvents events, UserMessageReaderType? userMessages)
    {
        _state = state;
        _events = events;
        _userMessages = userMessages;
    }

    /// <summary>Processes a message. Call it while the runtime executes. Lua errors are reported.</summary>
    /// <param name="message">The message.</param>
    /// <param name="sender">The player who sent it, or <see langword="null"/> when the server did.</param>
    public void Receive(NetworkMessage message, GamePlayer? sender = null)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (message.Channel == NetworkChannel.UserMessage)
        {
            // Only a server sends user messages.
            if (sender is not null || _userMessages is null)
            {
                throw new ArgumentException("Only a client receives user messages.", nameof(message));
            }

            _userMessages.Receive(message);
            return;
        }

        _state.Reader = new BitReader(message.Data, message.BitCount);
        try
        {
            var length = ScriptValue.FromNumber(message.BitCount);
            _events.CallLibrary("net", "Incoming", sender is null ? [length] : [length, sender.Value]);
        }
        finally
        {
            _state.Reader = null;
        }
    }
}
