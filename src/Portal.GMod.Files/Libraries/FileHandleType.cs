using System.Buffers.Binary;
using System.Globalization;
using System.Text;
using Portal.GMod.Files.Handles;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Files.Libraries;

/// <summary>Exposes <see cref="FileHandle"/> to Lua as the <c>File</c> type.</summary>
internal sealed class FileHandleType(MetaTableRegistry registry)
{
    private const string Name = "File";
    private const int TypeId = 34;

    private ILuaExecutionContext? _context;
    private ILuaTable? _metatable;

    public void Install(ILuaExecutionContext context)
    {
        _context = context;
        _metatable = context.CreateTable();
        registry.AddHostType(Name, TypeId, _metatable);
        _metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(_metatable);
        AddMetamethod("__tostring", arguments => [ScriptValue.FromText($"File [{GetHandle(arguments).Path}]")]);

        InstallNavigation();
        InstallReaders();
        InstallWriters();
    }

    public ScriptValue Create(FileHandle handle) => _context!.CreateUserData(handle, _metatable!);

    private void InstallNavigation()
    {
        AddMethod("Close", (file, _) => Save(file, file.Close()));
        AddMethod("Flush", (file, _) => Save(file, file.Commit()));
        AddMethod("Size", (file, _) => [ScriptValue.FromNumber(file.Size)]);
        AddMethod("Tell", (file, _) => [ScriptValue.FromNumber(file.Position)]);
        AddMethod("EndOfFile", (file, _) => [ScriptValue.FromBoolean(file.Position >= file.Size)]);
        AddMethod("Seek", (file, arguments) =>
        {
            file.Position = FileNumber.ToInteger(arguments.GetNumber(1));
            return [];
        });
        AddMethod("Skip", (file, arguments) =>
        {
            var amount = FileNumber.ToInteger(arguments.GetNumber(1));
            file.Position += Math.Clamp(amount, -file.Position, file.Size - file.Position);
            return [ScriptValue.FromNumber(amount)];
        });
    }

    private void InstallReaders()
    {
        AddMethod("Read", (file, arguments) =>
        {
            var length = FileNumber.ToInteger(arguments.GetOptionalNumber(1) ?? file.Size);
            return length >= 0 ? [ToText(file.Read(length))] : throw arguments.BadArgument(1, "positive number");
        });
        AddMethod("ReadLine", (file, _) => [ToText(file.ReadLine())]);
        AddReader("ReadBool", 1, bytes => ScriptValue.FromBoolean(bytes[0] != 0));
        AddReader("ReadByte", 1, bytes => ScriptValue.FromNumber(bytes[0]));
        AddReader("ReadShort", 2, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadInt16LittleEndian(bytes)));
        AddReader("ReadUShort", 2, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadUInt16LittleEndian(bytes)));
        AddReader("ReadLong", 4, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadInt32LittleEndian(bytes)));
        AddReader("ReadULong", 4, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadUInt32LittleEndian(bytes)));
        AddReader("ReadFloat", 4, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadSingleLittleEndian(bytes)));
        AddReader("ReadDouble", 8, bytes => ScriptValue.FromNumber(BinaryPrimitives.ReadDoubleLittleEndian(bytes)));

        // Lua numbers cannot hold every 64-bit integer.
        AddReader("ReadUInt64", 8, bytes => ScriptValue.FromText(
            BinaryPrimitives.ReadUInt64LittleEndian(bytes).ToString(CultureInfo.InvariantCulture)));
    }

    private void InstallWriters()
    {
        AddWriter("Write", arguments => Encoding.Latin1.GetBytes(arguments.GetString(1)));
        AddWriter("WriteBool", arguments => [arguments[1].IsTruthy ? (byte)1 : (byte)0]);
        AddWriter("WriteByte", arguments => FileNumber.ToBytes(arguments.GetNumber(1), 1));
        AddWriter("WriteShort", arguments => FileNumber.ToBytes(arguments.GetNumber(1), 2));
        AddWriter("WriteUShort", arguments => FileNumber.ToBytes(arguments.GetNumber(1), 2));
        AddWriter("WriteLong", arguments => FileNumber.ToBytes(arguments.GetNumber(1), 4));
        AddWriter("WriteULong", arguments => FileNumber.ToBytes(arguments.GetNumber(1), 4));
        AddWriter("WriteFloat", arguments =>
        {
            var bytes = new byte[4];
            BinaryPrimitives.WriteSingleLittleEndian(bytes, (float)arguments.GetNumber(1));
            return bytes;
        });
        AddWriter("WriteDouble", arguments =>
        {
            var bytes = new byte[8];
            BinaryPrimitives.WriteDoubleLittleEndian(bytes, arguments.GetNumber(1));
            return bytes;
        });
        AddWriter("WriteUInt64", arguments =>
        {
            var text = arguments.GetString(1);
            if (!ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                throw arguments.BadArgument(1, "unsigned 64-bit integer");
            }

            var bytes = new byte[8];
            BinaryPrimitives.WriteUInt64LittleEndian(bytes, value);
            return bytes;
        });
    }

    private void AddReader(string name, int length, Func<byte[], ScriptValue> convert) => AddMethod(
        name,
        (file, _) => [file.ReadExactly(length) is { } bytes ? convert(bytes) : ScriptValue.Nil]);

    private void AddWriter(string name, Func<HostCallArguments, byte[]> convert) => AddMethod(name, (file, arguments) =>
        file.Write(convert(arguments))
            ? []
            : throw new LuaExecutionException(LuaErrorKind.Runtime, $"file '{file.Path}' is not open for writing"));

    private void AddMethod(string name, Func<FileHandle, HostCallArguments, ScriptValue[]> method) =>
        AddMetamethod(name, arguments =>
        {
            var file = GetHandle(arguments);
            return file.IsClosed
                ? throw new LuaExecutionException(LuaErrorKind.Runtime, $"file '{file.Path}' is closed")
                : method(file, arguments);
        });

    private void AddMetamethod(string name, HostFunction function) =>
        _metatable![ScriptValue.FromText(name)] = ScriptValue.FromFunction(_context!.CreateFunction(name, function));

    private ScriptValue[] Save(FileHandle file, bool isSaved)
    {
        if (!isSaved)
        {
            // Neither method returns a result, so the loss would be invisible.
            _context!.ReportError(new LuaError(LuaErrorKind.Runtime, $"couldn't write file '{file.Path}'"));
        }

        return [];
    }

    private static FileHandle GetHandle(HostCallArguments arguments) =>
        arguments[0].TryGetHostObject<FileHandle>(out var file) ? file : throw arguments.BadArgument(0, Name);

    private static ScriptValue ToText(byte[]? bytes) =>
        bytes is { Length: > 0 } ? ScriptValue.FromByteString(Encoding.Latin1.GetString(bytes)) : ScriptValue.Nil;
}
