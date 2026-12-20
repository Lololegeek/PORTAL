using System.Globalization;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Converts text to 64-bit integers, which Lua numbers cannot hold.</summary>
internal static class UnsignedText
{
    /// <summary>Reads the digits at the start of a text. Larger numbers become the largest one.</summary>
    public static ulong Parse(string text)
    {
        var digits = text.AsSpan().TrimStart();
        var end = digits.IndexOfAnyExceptInRange('0', '9');
        digits = end < 0 ? digits : digits[..end];
        if (digits.IsEmpty)
        {
            return 0;
        }

        return ulong.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            ? value
            : ulong.MaxValue;
    }
}
