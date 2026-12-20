using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>Provides the <c>bit</c> library of LuaJIT, which works on signed 32-bit integers.</summary>
public sealed class BitLibrary : ILuaLibrary
{
    private const double TwoToThe32 = 4294967296;
    private const int MaxHexDigits = 8;

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        RegisterUnary(context, "tobit", value => value);
        RegisterUnary(context, "bnot", value => ~value);
        RegisterUnary(context, "bswap", BinaryPrimitives.ReverseEndianness);

        RegisterFold(context, "band", (left, right) => left & right);
        RegisterFold(context, "bor", (left, right) => left | right);
        RegisterFold(context, "bxor", (left, right) => left ^ right);

        // C# shifts, like LuaJIT, only use the lower five bits of the count.
        RegisterShift(context, "lshift", (value, count) => value << count);
        RegisterShift(context, "rshift", (value, count) => value >>> count);
        RegisterShift(context, "arshift", (value, count) => value >> count);
        RegisterShift(context, "rol", (value, count) => (int)BitOperations.RotateLeft((uint)value, count));
        RegisterShift(context, "ror", (value, count) => (int)BitOperations.RotateRight((uint)value, count));

        context.Register("bit.tohex", ToHex);
    }

    private static void RegisterUnary(ILuaExecutionContext context, string name, Func<int, int> operation) =>
        context.Register($"bit.{name}", arguments => [ScriptValue.FromNumber(operation(GetBits(arguments, 0)))]);

    private static void RegisterShift(ILuaExecutionContext context, string name, Func<int, int, int> operation) =>
        context.Register(
            $"bit.{name}",
            arguments => [ScriptValue.FromNumber(operation(GetBits(arguments, 0), GetBits(arguments, 1)))]);

    private static void RegisterFold(ILuaExecutionContext context, string name, Func<int, int, int> operation) =>
        context.Register($"bit.{name}", arguments =>
        {
            var result = GetBits(arguments, 0);
            for (var i = 1; i < arguments.Count; i++)
            {
                result = operation(result, GetBits(arguments, i));
            }

            return [ScriptValue.FromNumber(result)];
        });

    private static ScriptValue[] ToHex(HostCallArguments arguments)
    {
        var value = GetBits(arguments, 0);
        var digits = arguments[1].IsNil ? MaxHexDigits : GetBits(arguments, 1);
        var count = (int)Math.Min(Math.Abs((long)digits), MaxHexDigits);
        var text = value.ToString(digits < 0 ? "X8" : "x8", CultureInfo.InvariantCulture);
        return [ScriptValue.FromText(text[^count..])];
    }

    /// <summary>Rounds to the nearest integer and keeps its lower 32 bits.</summary>
    private static int GetBits(HostCallArguments arguments, int index)
    {
        var number = Math.Round(arguments.GetNumber(index), MidpointRounding.ToEven);
        return double.IsFinite(number) ? unchecked((int)(uint)(long)ModuloTwoToThe32(number)) : 0;
    }

    private static double ModuloTwoToThe32(double number)
    {
        var remainder = number % TwoToThe32;
        return remainder < 0 ? remainder + TwoToThe32 : remainder;
    }
}
