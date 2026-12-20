using System.Globalization;

namespace Portal.Runtime.Abstractions;

/// <summary>Converts numbers to text the way Lua does.</summary>
public static class LuaNumber
{
    /// <summary>Formats a number like C's <c>%.14g</c>, which Lua uses for <c>tostring</c>.</summary>
    /// <param name="value">The number.</param>
    public static string Format(double value) => FormatGeneral(value, 14);

    /// <summary>Formats a number like C's <c>%g</c>.</summary>
    /// <param name="value">The number.</param>
    /// <param name="significantDigits">The maximum number of significant digits, at least one.</param>
    public static string FormatGeneral(double value, int significantDigits)
    {
        if (!double.IsFinite(value))
        {
            return double.IsNaN(value) ? "nan" : value > 0 ? "inf" : "-inf";
        }

        return value
            .ToString(string.Create(CultureInfo.InvariantCulture, $"G{significantDigits}"), CultureInfo.InvariantCulture)
            .Replace('E', 'e');
    }
}
