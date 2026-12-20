using System.Globalization;
using System.Numerics;

namespace Portal.GMod.Json;

/// <summary>
/// The text form of vectors, <c>[x y z]</c>, and angles, <c>{p y r}</c>, inside JSON strings.
/// </summary>
internal static class GeometryText
{
    private const int Decimals = 4;

    /// <summary>Writes the components between two brackets, with at most four decimals.</summary>
    public static string Format(char open, Vector3 components, char close) =>
        $"{open}{Format(components.X)} {Format(components.Y)} {Format(components.Z)}{close}";

    /// <summary>Reads text written by <see cref="Format(char, Vector3, char)"/>.</summary>
    public static bool TryParse(string text, char open, char close, out Vector3 components)
    {
        components = default;
        if (text.Length < 2 || text[0] != open || text[^1] != close)
        {
            return false;
        }

        var parts = text[1..^1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3
            || !TryParse(parts[0], out var x)
            || !TryParse(parts[1], out var y)
            || !TryParse(parts[2], out var z))
        {
            return false;
        }

        components = new Vector3(x, y, z);
        return true;
    }

    private static string Format(float component)
    {
        var rounded = Math.Round((double)component, Decimals, MidpointRounding.AwayFromZero);
        var text = rounded.ToString("F4", CultureInfo.InvariantCulture);
        return text.Contains('.', StringComparison.Ordinal) ? text.TrimEnd('0').TrimEnd('.') : text;
    }

    private static bool TryParse(string text, out float component) =>
        float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out component);
}
