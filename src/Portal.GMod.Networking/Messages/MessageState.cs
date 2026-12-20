using Portal.GMod.Networking.Transport;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Messages;

/// <summary>The message being written and the message being read. There is at most one of each.</summary>
internal sealed class MessageState
{
    /// <summary>The message started with <c>net.Start</c>, if any.</summary>
    public OutgoingMessage? Outgoing { get; set; }

    /// <summary>The message being received, if any.</summary>
    public BitReader? Reader { get; set; }

    public void Clear()
    {
        Outgoing = null;
        Reader = null;
    }

    /// <summary>Gets the writer of the current message.</summary>
    /// <param name="function">The function that needs it.</param>
    /// <exception cref="LuaExecutionException">No message was started.</exception>
    public BitWriter GetWriter(string function) => GetOutgoing(function).Writer;

    /// <summary>Ends the current message, which is ready to be sent.</summary>
    /// <param name="function">The function that sends it.</param>
    /// <exception cref="LuaExecutionException">No message was started, or it is too large.</exception>
    public NetworkMessage Finish(string function)
    {
        var message = GetOutgoing(function);
        Outgoing = null;
        return message.Writer.HasOverflowed
            ? throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                $"the net message '{LuaText.Decode(message.Name)}' is larger than {OutgoingMessage.MaxBytes} bytes")
            : message.Build();
    }

    private OutgoingMessage GetOutgoing(string function) => Outgoing
        ?? throw new LuaExecutionException(LuaErrorKind.Runtime, $"net.{function} was called without net.Start");
}
