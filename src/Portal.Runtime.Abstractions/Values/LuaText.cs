using System.Text;

namespace Portal.Runtime.Abstractions;

/// <summary>
/// Converts between .NET text and Lua byte strings.
/// A Lua byte string is a <see cref="string"/> in which every character holds one byte (0-255).
/// </summary>
public static class LuaText
{
    /// <summary>Encodes .NET text as the UTF-8 bytes of a Lua string.</summary>
    /// <param name="text">The text to encode.</param>
    public static string Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Ascii.IsValid(text) ? text : Encoding.Latin1.GetString(Encoding.UTF8.GetBytes(text));
    }

    /// <summary>Decodes a Lua byte string as UTF-8. Invalid sequences become U+FFFD.</summary>
    /// <param name="bytes">The Lua byte string to decode.</param>
    public static string Decode(string bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        return Ascii.IsValid(bytes) ? bytes : Encoding.UTF8.GetString(Encoding.Latin1.GetBytes(bytes));
    }
}
