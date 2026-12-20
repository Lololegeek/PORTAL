using System.Text;
using Portal.GMod.Entities;
using Portal.GMod.Entities.Libraries;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.UserMessages;

/// <summary>
/// Provides the <c>umsg</c> library, which sends user messages: the name, then the values. Both sides are PORTAL, so
/// the bits are not those of the engine; only the size limit is.
/// </summary>
internal sealed class UserMessageFunctions(
    INetworkTransport transport,
    PlayerManager players,
    GeometryLibrary geometry) : ILuaLibrary
{
    /// <summary>The engine limit, name included.</summary>
    public const int MaxBytes = 256;

    /// <summary>Entities travel as their index; this one means <c>NULL</c>.</summary>
    public const int NoEntity = ushort.MaxValue;

    private PendingMessage? _pending;

    public void Install(ILuaExecutionContext context)
    {
        _pending = null;
        context.Register("umsg.Start", arguments =>
        {
            if (_pending is not null)
            {
                throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    $"umsg.Start was called before the end of the user message '{_pending.Name}'");
            }

            var name = arguments.GetString(0);
            var writer = new BitWriter(MaxBytes * 8);
            writer.WriteBytes(name);
            writer.Write(0, 8);
            _pending = new PendingMessage(LuaText.Decode(name), writer, GetRecipients(arguments[1]));
            return [];
        });
        context.Register("umsg.End", _ =>
        {
            var message = _pending ?? throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                "umsg.End was called without umsg.Start");
            _pending = null;
            if (message.Writer.HasOverflowed)
            {
                throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    $"the user message '{message.Name}' is larger than {MaxBytes} bytes");
            }

            var data = new NetworkMessage(
                message.Writer.Data,
                message.Writer.BitCount,
                IsReliable: true,
                NetworkChannel.UserMessage);
            foreach (var player in message.Recipients.Where(player => !player.IsRemoved && !player.Profile.IsBot))
            {
                transport.SendToClient(player, data);
            }

            return [];
        });

        Register("Bool", (writer, arguments) => writer.WriteFlag(arguments[0].IsTruthy));
        Register("Char", (writer, arguments) => WriteInteger(writer, arguments, 8));
        Register("Short", (writer, arguments) => WriteInteger(writer, arguments, 16));
        Register("Long", (writer, arguments) => WriteInteger(writer, arguments, 32));
        Register("Float", (writer, arguments) =>
            writer.Write(BitConverter.SingleToUInt32Bits((float)arguments.GetNumber(0)), 32));
        Register("String", (writer, arguments) =>
        {
            writer.WriteBytes(arguments.GetString(0).Split('\0')[0]);
            writer.Write(0, 8);
        });
        Register("Vector", (writer, arguments) => VectorCodec.Write(writer, geometry.GetVector(arguments, 0)));
        Register("Angle", (writer, arguments) => VectorCodec.Write(writer, geometry.GetAngle(arguments, 0)));
        Register("VectorNormal", (writer, arguments) => NormalCodec.Write(writer, geometry.GetVector(arguments, 0)));
        Register("Entity", (writer, arguments) =>
            writer.Write((ulong)(EntityLibrary.FindEntity(arguments[0])?.Index ?? NoEntity), 16));

        // The engine sends a number in place of a pooled string; here, strings are always sent whole.
        context.Register("umsg.PoolString", arguments =>
        {
            arguments.GetString(0);
            return [];
        });

        void Register(string name, Action<BitWriter, HostCallArguments> write) =>
            context.Register($"umsg.{name}", arguments =>
            {
                var writer = _pending?.Writer ?? throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    $"umsg.{name} was called without umsg.Start");
                write(writer, arguments);
                return [];
            });
    }

    private static void WriteInteger(BitWriter writer, HostCallArguments arguments, int bits) =>
        writer.Write((ulong)EngineInteger.From(arguments.GetNumber(0)), bits);

    /// <summary>A player, the players of a filter, or everyone for any other value.</summary>
    private IReadOnlyList<GamePlayer> GetRecipients(ScriptValue target) =>
        EntityLibrary.FindPlayer(target) is { } player ? [player]
        : RecipientFilterType.Find(target) is { } filter ? [.. filter.Players]
        : players.All;

    private sealed record PendingMessage(string Name, BitWriter Writer, IReadOnlyList<GamePlayer> Recipients);
}
