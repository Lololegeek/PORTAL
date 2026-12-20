using Portal.GMod.Networking.Messages;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Provides the functions that start, cancel and measure messages.</summary>
internal sealed class MessageFunctions(MessageState state, NetworkStringTable strings) : ILuaLibrary
{
    /// <summary>The engine adds its own message type, which <c>net.BytesWritten</c> includes.</summary>
    private const int EngineBits = 8;

    public void Install(ILuaExecutionContext context)
    {
        context.Register("net.Start", arguments =>
        {
            var name = arguments.GetString(0);
            if (!strings.TryGetId(name, out var id))
            {
                throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    $"Calling net.Start with unpooled message name '{LuaText.Decode(name)}'! "
                    + "Add it with util.AddNetworkString on the server first");
            }

            // A message that was never sent is lost.
            state.Outgoing = new OutgoingMessage(name, id, isReliable: !arguments[1].IsTruthy);
            return [ScriptValue.FromBoolean(true)];
        });
        context.Register("net.Abort", _ =>
        {
            state.Outgoing = null;
            return [];
        });
        context.Register("net.BytesWritten", _ =>
        {
            if (state.Outgoing is not { } message)
            {
                return [ScriptValue.Nil];
            }

            var bits = message.Writer.BitCount + EngineBits;
            return [ScriptValue.FromNumber((bits + 7) / 8), ScriptValue.FromNumber(bits)];
        });
        context.Register("net.BytesLeft", _ => state.Reader is { } reader
            ? [ScriptValue.FromNumber(reader.BitsLeft / 8), ScriptValue.FromNumber(reader.BitsLeft)]
            : [ScriptValue.Nil]);
    }
}
