using System.Globalization;
using System.Text;

namespace Portal.GMod.Json.Writing;

/// <summary>Writes JSON punctuation, indentation and strings. Text is made of Lua byte strings.</summary>
internal sealed class JsonTextWriter(bool indented)
{
    private readonly StringBuilder _text = new();
    private int _depth;
    private bool _isFirstItem = true;

    public void BeginArray() => Begin('[');

    public void EndArray() => End(']');

    public void BeginObject() => Begin('{');

    public void EndObject() => End('}');

    /// <summary>Starts an array element or an object member.</summary>
    public void BeginItem()
    {
        if (!_isFirstItem)
        {
            _text.Append(',');
        }

        _isFirstItem = false;
        BreakLine();
    }

    public void WriteName(string name)
    {
        WriteString(name);
        _text.Append(indented ? ": " : ":");
    }

    public void WriteRaw(string json) => _text.Append(json);

    public void WriteString(string text)
    {
        _text.Append('"');
        foreach (var character in text)
        {
            _ = character switch
            {
                '"' => _text.Append("\\\""),
                '\\' => _text.Append(@"\\"),
                '\b' => _text.Append(@"\b"),
                '\f' => _text.Append(@"\f"),
                '\n' => _text.Append(@"\n"),
                '\r' => _text.Append(@"\r"),
                '\t' => _text.Append(@"\t"),
                < ' ' => _text.Append(CultureInfo.InvariantCulture, $"\\u{(int)character:X4}"),
                _ => _text.Append(character),
            };
        }

        _text.Append('"');
    }

    public override string ToString() => _text.ToString();

    private void Begin(char bracket)
    {
        _text.Append(bracket);
        _depth++;
        _isFirstItem = true;
    }

    private void End(char bracket)
    {
        _depth--;
        if (!_isFirstItem)
        {
            BreakLine();
        }

        _text.Append(bracket);
        _isFirstItem = false;
    }

    private void BreakLine()
    {
        if (indented)
        {
            _text.Append('\n').Append('\t', _depth);
        }
    }
}
