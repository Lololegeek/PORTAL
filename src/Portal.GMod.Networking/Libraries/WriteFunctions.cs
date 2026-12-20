using Portal.GMod.Networking.Messages;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Provides the functions that write values in the current message.</summary>
internal sealed class WriteFunctions(MessageState state, GeometryLibrary geometry) : ILuaLibrary
{
    private const int CharactersPerInstruction = 16;

    public void Install(ILuaExecutionContext context)
    {
        Register("WriteBit", (writer, arguments) => writer.WriteFlag(arguments[0].IsTruthy));
        Register("WriteInt", WriteInteger);
        Register("WriteUInt", WriteInteger);
        Register("WriteUInt64", (writer, arguments) => writer.Write(UnsignedText.Parse(arguments.GetString(0)), 64));
        Register("WriteFloat", (writer, arguments) =>
            writer.Write(BitConverter.SingleToUInt32Bits((float)arguments.GetNumber(0)), 32));
        Register("WriteDouble", (writer, arguments) =>
            writer.Write(BitConverter.DoubleToUInt64Bits(arguments.GetNumber(0)), 64));
        Register("WriteVector", (writer, arguments) => VectorCodec.Write(writer, geometry.GetVector(arguments, 0)));
        Register("WriteAngle", (writer, arguments) => VectorCodec.Write(writer, geometry.GetAngle(arguments, 0)));
        Register("WriteNormal", (writer, arguments) => NormalCodec.Write(writer, geometry.GetVector(arguments, 0)));
        Register("WriteString", (writer, arguments) =>
        {
            // The text ends at the first null byte, and another one marks its end.
            var text = arguments.GetString(0);
            var end = text.IndexOf('\0', StringComparison.Ordinal);
            WriteBytes(writer, end < 0 ? text : text.AsSpan(0, end));
            writer.Write(0, 8);
        });
        Register("WriteData", (writer, arguments) =>
        {
            var data = arguments.GetString(0);
            var length = arguments.GetOptionalNumber(1) ?? data.Length;
            WriteBytes(writer, data.AsSpan(0, (int)Math.Clamp(length, 0, data.Length)));
        });

        void Register(string name, Action<BitWriter, HostCallArguments> write) =>
            context.Register($"net.{name}", arguments =>
            {
                write(state.GetWriter(name), arguments);
                return [];
            });

        void WriteBytes(BitWriter writer, ReadOnlySpan<char> bytes)
        {
            context.Charge(bytes.Length / CharactersPerInstruction);
            writer.WriteBytes(bytes);
        }
    }

    /// <summary>Signed and unsigned numbers only differ when they are read.</summary>
    private static void WriteInteger(BitWriter writer, HostCallArguments arguments)
    {
        var number = arguments.GetNumber(0);
        var integer = double.IsNaN(number) ? 0 : (long)Math.Clamp(number, long.MinValue, long.MaxValue);
        writer.Write((ulong)integer, BitCount.Get(arguments, 1));
    }
}
