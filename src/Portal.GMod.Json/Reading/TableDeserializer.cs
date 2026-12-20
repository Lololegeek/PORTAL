using System.Text;
using System.Text.Json;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Json.Reading;

/// <summary>Converts one JSON text to a Lua table.</summary>
internal sealed class TableDeserializer(
    ILuaExecutionContext context,
    GeometryLibrary geometry,
    JsonReadOptions options)
{
    /// <summary>The number of keys Garry's Mod reads, all tables included. It ignores the others.</summary>
    private const int MaxKeys = 15_000;

    private static readonly JsonReaderOptions _readerOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
        MaxDepth = JsonLibrary.MaxDepth,
    };

    private int _keyCount;

    /// <summary>Returns the table, or <see langword="null"/> when the text is not a valid object or array.</summary>
    /// <param name="json">A Lua byte string.</param>
    public ILuaTable? Deserialize(string json)
    {
        context.Charge(json.Length / 64);
        ReadOnlySpan<byte> bytes = Encoding.Latin1.GetBytes(json);
        if (bytes.StartsWith(Encoding.UTF8.Preamble))
        {
            bytes = bytes[Encoding.UTF8.Preamble.Length..];
        }

        var reader = new Utf8JsonReader(bytes, _readerOptions);
        try
        {
            if (!reader.Read() || reader.TokenType is not (JsonTokenType.StartObject or JsonTokenType.StartArray))
            {
                return null;
            }

            var table = ReadTable(ref reader);
            return reader.Read() ? null : table;
        }
        catch (JsonException)
        {
            // Returning nil is how the function reports invalid JSON.
            return null;
        }
    }

    private ILuaTable ReadTable(ref Utf8JsonReader reader)
    {
        var table = context.CreateTable();
        if (reader.TokenType == JsonTokenType.StartArray)
        {
            ReadElements(ref reader, table);
        }
        else
        {
            ReadMembers(ref reader, table);
        }

        return table;
    }

    private void ReadElements(ref Utf8JsonReader reader, ILuaTable table)
    {
        for (var index = 1; reader.Read() && reader.TokenType != JsonTokenType.EndArray; index++)
        {
            Add(table, ScriptValue.FromNumber(index), ReadValue(ref reader));
        }
    }

    private void ReadMembers(ref Utf8JsonReader reader, ILuaTable table)
    {
        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            var name = JsonStringReader.Read(ref reader);
            reader.Read();
            var value = ReadValue(ref reader);
            Add(table, options.IgnoreConversions ? ScriptValue.FromByteString(name) : JsonKey.Parse(name), value);
        }
    }

    private ScriptValue ReadValue(ref Utf8JsonReader reader)
    {
        context.Charge(1);
        return reader.TokenType switch
        {
            JsonTokenType.StartObject or JsonTokenType.StartArray => ScriptValue.FromTable(ReadTable(ref reader)),
            JsonTokenType.String => ConvertString(JsonStringReader.Read(ref reader)),
            JsonTokenType.Number => ReadNumber(ref reader),
            JsonTokenType.True => ScriptValue.FromBoolean(true),
            JsonTokenType.False => ScriptValue.FromBoolean(false),
            _ => ScriptValue.Nil,
        };
    }

    private static ScriptValue ReadNumber(ref Utf8JsonReader reader) =>
        reader.TryGetDouble(out var number) && double.IsFinite(number)
            ? ScriptValue.FromNumber(number)
            : throw new JsonException("The number is out of range.");

    private ScriptValue ConvertString(string text)
    {
        if (GeometryText.TryParse(text, '[', ']', out var vector))
        {
            return geometry.CreateVector(vector);
        }

        return GeometryText.TryParse(text, '{', '}', out var angle)
            ? geometry.CreateAngle(angle)
            : ScriptValue.FromByteString(text);
    }

    private void Add(ILuaTable table, ScriptValue key, ScriptValue value)
    {
        if (!value.IsNil && (options.IgnoreLimits || _keyCount++ < MaxKeys))
        {
            table[key] = value;
        }
    }
}
