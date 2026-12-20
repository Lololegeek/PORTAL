using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Portal.GMod.Json.Reading;

/// <summary>
/// Reads JSON strings as Lua byte strings. The .NET reader refuses text that is not valid UTF-8, which Lua allows.
/// </summary>
internal static class JsonStringReader
{
    private const int UnicodeEscapeLength = 4;

    /// <summary>Reads the string or the property name the reader is on.</summary>
    /// <exception cref="JsonException">The string has an unpaired surrogate.</exception>
    public static string Read(ref Utf8JsonReader reader) => reader.ValueIsEscaped
        ? Unescape(reader.ValueSpan)
        : Encoding.Latin1.GetString(reader.ValueSpan);

    /// <summary>Replaces the escape sequences, whose syntax the reader has already checked.</summary>
    private static string Unescape(ReadOnlySpan<byte> bytes)
    {
        var text = new StringBuilder(bytes.Length);
        while (!bytes.IsEmpty)
        {
            if (bytes[0] != '\\')
            {
                text.Append((char)bytes[0]);
                bytes = bytes[1..];
                continue;
            }

            var escape = (char)bytes[1];
            bytes = bytes[2..];
            if (escape == 'u')
            {
                text.Append(LuaCharacters(ReadCodePoint(ref bytes)));
                continue;
            }

            text.Append(escape switch
            {
                'b' => '\b',
                'f' => '\f',
                'n' => '\n',
                'r' => '\r',
                't' => '\t',
                _ => escape,
            });
        }

        return text.ToString();
    }

    private static Rune ReadCodePoint(ref ReadOnlySpan<byte> bytes)
    {
        var first = ReadCodeUnit(ref bytes);
        if (Rune.TryCreate(first, out var rune))
        {
            return rune;
        }

        if (bytes.StartsWith(@"\u"u8))
        {
            bytes = bytes[2..];
            if (Rune.TryCreate(first, ReadCodeUnit(ref bytes), out rune))
            {
                return rune;
            }
        }

        throw new JsonException("The string has an unpaired surrogate.");
    }

    private static char ReadCodeUnit(ref ReadOnlySpan<byte> bytes)
    {
        var digits = Encoding.ASCII.GetString(bytes[..UnicodeEscapeLength]);
        bytes = bytes[UnicodeEscapeLength..];
        return (char)ushort.Parse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
    }

    private static string LuaCharacters(Rune rune)
    {
        Span<byte> buffer = stackalloc byte[4];
        return rune.TryEncodeToUtf8(buffer, out var length)
            ? Encoding.Latin1.GetString(buffer[..length])
            : throw new InvalidOperationException("A code point always fits in four bytes.");
    }
}
