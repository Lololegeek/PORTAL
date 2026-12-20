using System.Globalization;

namespace Portal.GMod.Commands.Variables;

/// <summary>A setting that scripts, commands and the host can change. Values are text, as in the Source engine.</summary>
public sealed class ConsoleVariable
{
    internal ConsoleVariable(string name, string defaultValue)
    {
        Name = name;
        Default = defaultValue;
        Value = defaultValue;
    }

    /// <summary>The name.</summary>
    public string Name { get; }

    /// <summary>The value at the start.</summary>
    public string Default { get; }

    /// <summary>The current value. Change it with <see cref="ConsoleVariableTable.Set"/>.</summary>
    public string Value { get; internal set; }

    /// <summary>What the variable does.</summary>
    public string Help { get; init; } = string.Empty;

    /// <summary>The <c>FCVAR_*</c> flags.</summary>
    public long Flags { get; init; }

    /// <summary>The smallest value, if any.</summary>
    public double? Min { get; init; }

    /// <summary>The largest value, if any.</summary>
    public double? Max { get; init; }

    /// <summary>The number at the start of the value, or 0.</summary>
    public double Number => ParseNumber(Value);

    /// <summary>Applies the limits to a value.</summary>
    internal string Clamp(string value)
    {
        var number = ParseNumber(value);
        var clamped = Math.Min(Math.Max(number, Min ?? double.MinValue), Max ?? double.MaxValue);
        return clamped.Equals(number) ? value : clamped.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Reads the number at the start of a text, as C does.</summary>
    private static double ParseNumber(string text)
    {
        var span = text.AsSpan().TrimStart();
        var end = 0;
        var hasPoint = false;
        while (end < span.Length
            && (char.IsAsciiDigit(span[end]) || (end == 0 && span[end] is '-' or '+') || (!hasPoint && span[end] == '.')))
        {
            hasPoint |= span[end] == '.';
            end++;
        }

        return double.TryParse(span[..end], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : 0;
    }
}
