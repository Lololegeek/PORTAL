using System.Globalization;
using System.Text.RegularExpressions;

namespace Portal.Runtime.Lua.Standard;

/// <summary>One conversion of a <c>string.format</c> template, such as <c>%-5.2f</c>.</summary>
/// <param name="Conversion">The conversion character.</param>
/// <param name="Flags">The flags before the width.</param>
/// <param name="Width">The minimum width.</param>
/// <param name="Precision">The precision, if given.</param>
/// <param name="Length">The number of characters in the template.</param>
internal readonly partial record struct FormatSpecification(
    char Conversion,
    string Flags,
    int Width,
    int? Precision,
    int Length)
{
    /// <summary>Reads the specification that starts at a percent sign, or returns <see langword="null"/>.</summary>
    public static FormatSpecification? Parse(string template, int start)
    {
        var match = Pattern().Match(template, start);
        if (!match.Success)
        {
            return null;
        }

        var precision = match.Groups["precision"];
        return new FormatSpecification(
            match.Groups["conversion"].Value[0],
            match.Groups["flags"].Value,
            ParseNumber(match.Groups["width"].Value),
            precision.Success ? ParseNumber(precision.Value) : null,
            match.Length);
    }

    /// <summary>Adds the sign and the padding to a formatted number.</summary>
    /// <param name="digits">The number without its sign.</param>
    /// <param name="sign">The sign of a negative number, or an empty string.</param>
    /// <param name="allowsZeroPadding">Whether the zero flag applies.</param>
    public string PadNumber(string digits, string sign, bool allowsZeroPadding = true)
    {
        if (sign.Length == 0)
        {
            sign = HasFlag('+') ? "+" : HasFlag(' ') ? " " : string.Empty;
        }

        return allowsZeroPadding && HasFlag('0') && !HasFlag('-')
            ? sign + digits.PadLeft(Width - sign.Length, '0')
            : Pad(sign + digits);
    }

    /// <summary>Pads text with spaces to the minimum width.</summary>
    /// <param name="text">The text.</param>
    public string Pad(string text) => HasFlag('-') ? text.PadRight(Width) : text.PadLeft(Width);

    /// <summary>Whether a flag was given.</summary>
    /// <param name="flag">The flag character.</param>
    public bool HasFlag(char flag) => Flags.Contains(flag, StringComparison.Ordinal);

    private static int ParseNumber(string text) =>
        text.Length == 0 ? 0 : int.Parse(text, CultureInfo.InvariantCulture);

    /// <summary>Like Lua, limits the width and the precision to two digits.</summary>
    [GeneratedRegex(@"\G%(?<flags>[-+ #0]*)(?<width>\d{0,2})(\.(?<precision>\d{0,2}))?(?<conversion>[a-zA-Z])")]
    private static partial Regex Pattern();
}
