using System.Globalization;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Standard;

/// <summary>Formats numbers like the <c>printf</c> function of C.</summary>
internal static class NumberFormatter
{
    private const int DefaultPrecision = 6;
    private const double TwoToThe63 = 9223372036854775808;

    /// <summary>Formats a number for <c>%d</c>, dropping its fraction.</summary>
    public static string FormatInteger(FormatSpecification specification, double value)
    {
        var integer = ToInteger(value);
        var digits = integer.ToString(CultureInfo.InvariantCulture).TrimStart('-');
        return PadInteger(specification, digits, integer < 0 ? "-" : string.Empty);
    }

    /// <summary>Formats a number for <c>%u</c>, <c>%x</c>, <c>%X</c> and <c>%o</c>, dropping its fraction.</summary>
    public static string FormatUnsigned(FormatSpecification specification, double value)
    {
        var bits = value >= TwoToThe63 ? (ulong)value : unchecked((ulong)ToInteger(value));
        var digits = specification.Conversion switch
        {
            'x' => bits.ToString("x", CultureInfo.InvariantCulture),
            'X' => bits.ToString("X", CultureInfo.InvariantCulture),
            'o' => ToOctal(bits),
            _ => bits.ToString(CultureInfo.InvariantCulture),
        };
        var prefix = (specification.HasFlag('#') && bits != 0, specification.Conversion) switch
        {
            (true, 'x') => "0x",
            (true, 'X') => "0X",
            (true, 'o') => "0",
            _ => string.Empty,
        };

        // The sign flags only apply to signed conversions.
        var unsigned = specification with { Flags = specification.Flags.Replace("+", "").Replace(" ", "") };
        return PadInteger(unsigned, digits, prefix);
    }

    /// <summary>Formats a number for <c>%f</c>, <c>%e</c>, <c>%g</c> and their uppercase forms.</summary>
    public static string FormatFloat(FormatSpecification specification, double value)
    {
        var sign = double.IsNegative(value) && !double.IsNaN(value) ? "-" : string.Empty;
        var magnitude = Math.Abs(value);
        var digits = !double.IsFinite(value) ? LuaNumber.Format(magnitude) : specification.Conversion switch
        {
            'f' or 'F' => FormatFixed(magnitude, specification.Precision ?? DefaultPrecision),
            'e' or 'E' => FormatExponent(magnitude, specification.Precision ?? DefaultPrecision),
            _ => LuaNumber.FormatGeneral(magnitude, Math.Max(specification.Precision ?? DefaultPrecision, 1)),
        };
        if (char.IsUpper(specification.Conversion))
        {
            digits = digits.ToUpperInvariant();
        }

        return specification.PadNumber(digits, sign, double.IsFinite(value));
    }

    private static string PadInteger(FormatSpecification specification, string digits, string sign) =>
        specification.PadNumber(
            digits.PadLeft(specification.Precision ?? 0, '0'),
            sign,
            specification.Precision is null);

    /// <summary>
    /// Formats with a fixed number of decimals. C rounds exact halves to the even digit, .NET away from zero.
    /// </summary>
    private static string FormatFixed(double magnitude, int decimals)
    {
        var rounded = ToFixed(magnitude, decimals);

        // Halfway values are multiples of 1 / 2^(decimals + 1), so one more decimal writes them exactly.
        if (!double.IsInteger(Math.ScaleB(magnitude, decimals + 1)))
        {
            return rounded;
        }

        var exact = ToFixed(magnitude, decimals + 1);
        var isHalfway = exact[^1] == '5';
        var truncated = exact[..^1].TrimEnd('.');
        return isHalfway && (truncated[^1] - '0') % 2 == 0 ? truncated : rounded;
    }

    private static string ToFixed(double value, int decimals) =>
        value.ToString(string.Create(CultureInfo.InvariantCulture, $"F{decimals}"), CultureInfo.InvariantCulture);

    /// <summary>Writes at least two exponent digits, where .NET writes at least three.</summary>
    private static string FormatExponent(double magnitude, int decimals)
    {
        var text = magnitude.ToString(
            string.Create(CultureInfo.InvariantCulture, $"e{decimals}"),
            CultureInfo.InvariantCulture);
        return text[^3] == '0' ? text.Remove(text.Length - 3, 1) : text;
    }

    private static string ToOctal(ulong value)
    {
        var digits = string.Empty;
        do
        {
            digits = (value % 8) + digits;
            value /= 8;
        }
        while (value != 0);

        return digits;
    }

    private static long ToInteger(double value) => value switch
    {
        double.NaN => long.MinValue,
        >= TwoToThe63 or < -TwoToThe63 => long.MinValue,
        _ => (long)value,
    };
}
