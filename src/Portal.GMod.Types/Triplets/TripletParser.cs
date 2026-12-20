using System.Globalization;
using System.Numerics;

namespace Portal.GMod.Types.Triplets;

/// <summary>Reads three numbers from text such as <c>1 2.5 -3</c>.</summary>
public static class TripletParser
{
    private static readonly char[] _separators = [' ', '\t'];

    /// <summary>Parses the text. Components that are missing or not numbers are zero.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The three numbers.</returns>
    public static Vector3 Parse(string text)
    {
        var parts = text.Split(_separators, StringSplitOptions.RemoveEmptyEntries);
        return new Vector3(ParseComponent(parts, 0), ParseComponent(parts, 1), ParseComponent(parts, 2));
    }

    private static float ParseComponent(string[] parts, int index) =>
        index < parts.Length
        && float.TryParse(parts[index], NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number
            : 0;
}
