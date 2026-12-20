using System.Text;
using Portal.GMod.Entities.Management;
using Portal.GMod.Hooks;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.GMod.Types;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.UserMessages;

/// <summary>
/// Provides the <c>bf_read</c> type and hands the user messages that arrive to <c>usermessage.IncomingMessage</c>.
/// Reading past the end returns zeros, as the engine does.
/// </summary>
internal sealed class UserMessageReaderType(
    MetaTableRegistry registry,
    EntityManager entities,
    GeometryLibrary geometry,
    EngineEvents events) : ILuaLibrary
{
    private const string TypeName = "bf_read";
    private const int TypeId = 26;

    private ILuaExecutionContext? _context;
    private ILuaTable? _metatable;

    public void Install(ILuaExecutionContext context)
    {
        _context = context;
        _metatable = context.CreateTable();
        registry.AddHostType(TypeName, TypeId, _metatable);
        _metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(_metatable);
        _metatable[ScriptValue.FromText("MetaName")] = ScriptValue.FromText(TypeName);

        Register("ReadBool", reader => ScriptValue.FromBoolean(reader.ReadFlag()));
        Register("ReadChar", reader => ReadInteger(reader, 8));
        Register("ReadShort", reader => ReadInteger(reader, 16));
        Register("ReadLong", reader => ReadInteger(reader, 32));
        Register("ReadFloat", reader =>
        {
            reader.TryRead(32, out var bits);
            return ScriptValue.FromNumber(BitConverter.UInt32BitsToSingle((uint)bits));
        });
        Register("ReadString", reader => ScriptValue.FromByteString(ReadText(reader)));
        Register("ReadVector", reader => geometry.CreateVector(VectorCodec.Read(reader)));
        Register("ReadAngle", reader => geometry.CreateAngle(VectorCodec.Read(reader)));
        Register("ReadVectorNormal", reader => geometry.CreateVector(NormalCodec.Read(reader)));
        Register("ReadEntity", reader =>
        {
            reader.TryRead(16, out var index);
            return entities.Find((int)index) is { } entity ? entity.Value : context.GetGlobal("NULL");
        });
        _metatable[ScriptValue.FromText("Reset")] = ScriptValue.FromFunction(context.CreateFunction("Reset", arguments =>
        {
            Get(arguments).Reset();
            return [];
        }));

        void Register(string name, Func<BitReader, ScriptValue> read) =>
            _metatable[ScriptValue.FromText(name)] = ScriptValue.FromFunction(context.CreateFunction(name, arguments =>
                [read(Get(arguments).Reader)]));
    }

    /// <summary>Hands a user message to the scripts.</summary>
    public void Receive(NetworkMessage message)
    {
        var reader = new BitReader(message.Data, message.BitCount);
        var name = ReadText(reader);
        var start = message.BitCount - reader.BitsLeft;
        var value = _context!.CreateUserData(new UserMessageReader(message.Data, message.BitCount, start), _metatable!);
        events.CallLibrary("usermessage", "IncomingMessage", ScriptValue.FromByteString(name), value);
    }

    private static UserMessageReader Get(HostCallArguments arguments) =>
        arguments[0].TryGetHostObject<UserMessageReader>(out var reader)
            ? reader
            : throw arguments.BadArgument(0, TypeName);

    private static ScriptValue ReadInteger(BitReader reader, int bits)
    {
        reader.TryRead(bits, out var value);

        // Shifting back copies the sign bit.
        return ScriptValue.FromNumber((long)(value << (64 - bits)) >> (64 - bits));
    }

    private static string ReadText(BitReader reader)
    {
        var text = new StringBuilder();
        while (reader.TryRead(8, out var value) && value != 0)
        {
            text.Append((char)value);
        }

        return text.ToString();
    }
}
