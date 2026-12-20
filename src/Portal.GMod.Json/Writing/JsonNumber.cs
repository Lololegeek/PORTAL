using System.Globalization;

namespace Portal.GMod.Json.Writing;

/// <summary>Writes numbers as Garry's Mod does: always as decimals, such as <c>5.0</c>.</summary>
internal static class JsonNumber
{
    private const int MaxIntegerDigits = 21;
    private const int MaxLeadingZeros = 5;

    /// <summary>Formats a number with the fewest digits that identify it. JSON has no infinity and no NaN.</summary>
    public static string Format(double value)
    {
        if (!double.IsFinite(value))
        {
            return "null";
        }

        var sign = double.IsNegative(value) ? "-" : string.Empty;
        return value == 0 ? sign + "0.0" : sign + FormatPositive(Math.Abs(value));
    }

    private static string FormatPositive(double value)
    {
        var (digits, pointPosition) = Decompose(value);
        if (pointPosition > MaxIntegerDigits || pointPosition < -MaxLeadingZeros)
        {
            var fraction = digits.Length > 1 ? "." + digits[1..] : string.Empty;
            return string.Create(CultureInfo.InvariantCulture, $"{digits[0]}{fraction}e{pointPosition - 1}");
        }

        if (pointPosition <= 0)
        {
            return "0." + new string('0', -pointPosition) + digits;
        }

        return digits.Length <= pointPosition
            ? digits.PadRight(pointPosition, '0') + ".0"
            : digits[..pointPosition] + "." + digits[pointPosition..];
    }

    /// <summary>Splits a number into its significant digits and the position of the decimal point among them.</summary>
    private static (string Digits, int PointPosition) Decompose(double value)
    {
        var parts = value.ToString("R", CultureInfo.InvariantCulture).Split('E');
        var exponent = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        var point = parts[0].IndexOf('.', StringComparison.Ordinal);
        var digits = parts[0].Replace(".", string.Empty, StringComparison.Ordinal);
        var significant = digits.TrimStart('0');
        var position = (point < 0 ? digits.Length : point) + exponent - (digits.Length - significant.Length);
        return (significant.TrimEnd('0'), position);
    }
}
