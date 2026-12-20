using System.Globalization;
using System.Numerics;
using System.Text;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>
/// Provides the functions that read values from the message being received. Without a message, or after its end,
/// they return the documented defaults.
/// </summary>
internal sealed class ReadFunctions(MessageState state, GeometryLibrary geometry) : ILuaLibrary
{
    private const int CharactersPerInstruction = 4;

    private static readonly BitReader _empty = new(ReadOnlyMemory<byte>.Empty, 0);

    public void Install(ILuaExecutionContext context)
    {
        Register("ReadHeader", (reader, _) => ReadUnsigned(reader, OutgoingMessage.HeaderBits));
        Register("ReadBit", (reader, _) => ReadUnsigned(reader, 1));
        Register("ReadUInt", (reader, arguments) => ReadUnsigned(reader, BitCount.Get(arguments, 0)));
        Register("ReadInt", (reader, arguments) =>
        {
            var count = BitCount.Get(arguments, 0);
            reader.TryRead(count, out var bits);

            // Shifting back copies the sign bit.
            return ScriptValue.FromNumber((long)(bits << (64 - count)) >> (64 - count));
        });
        Register("ReadUInt64", (reader, _) =>
        {
            reader.TryRead(64, out var bits);
            return ScriptValue.FromText(bits.ToString(CultureInfo.InvariantCulture));
        });
        Register("ReadFloat", (reader, _) =>
        {
            reader.TryRead(32, out var bits);
            return ScriptValue.FromNumber(BitConverter.UInt32BitsToSingle((uint)bits));
        });
        Register("ReadDouble", (reader, _) =>
        {
            reader.TryRead(64, out var bits);
            return ScriptValue.FromNumber(BitConverter.UInt64BitsToDouble(bits));
        });
        Register("ReadVector", (reader, _) => geometry.CreateVector(VectorCodec.Read(reader)));
        Register("ReadAngle", (reader, _) => geometry.CreateAngle(VectorCodec.Read(reader)));
        Register("ReadNormal", (reader, _) => geometry.CreateVector(NormalCodec.Read(reader)));
        Register("ReadString", (reader, _) =>
        {
            var text = new StringBuilder();
            while (reader.TryRead(8, out var value) && value != 0)
            {
                text.Append((char)value);
            }

            return CreateString(text);
        });
        Register("ReadData", (reader, arguments) =>
        {
            var length = arguments.GetNumber(0);
            if (!(length * 8 <= reader.BitsLeft))
            {
                reader.TryRead(int.MaxValue, out _);
                return ScriptValue.FromByteString("\0");
            }

            var data = new StringBuilder();
            while (data.Length < (int)length && reader.TryRead(8, out var value))
            {
                data.Append((char)value);
            }

            return CreateString(data);
        });

        void Register(string name, Func<BitReader, HostCallArguments, ScriptValue> read) =>
            context.Register($"net.{name}", arguments => [read(state.Reader ?? _empty, arguments)]);

        ScriptValue CreateString(StringBuilder bytes)
        {
            context.Charge(bytes.Length / CharactersPerInstruction);
            return ScriptValue.FromByteString(bytes.ToString());
        }
    }

    private static ScriptValue ReadUnsigned(BitReader reader, int count)
    {
        reader.TryRead(count, out var value);
        return ScriptValue.FromNumber(value);
    }
}
