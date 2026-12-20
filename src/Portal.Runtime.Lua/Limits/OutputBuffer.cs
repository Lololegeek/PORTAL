using System.Text;

namespace Portal.Runtime.Lua.Limits;

/// <summary>Captures output up to a maximum size.</summary>
internal sealed class OutputBuffer(int maxCharacters)
{
    private readonly List<string> _lines = [];
    private readonly StringBuilder _currentLine = new();
    private int _length;

    public bool TryWrite(string text)
    {
        if (text.Length > maxCharacters - _length)
        {
            return false;
        }

        _length += text.Length;
        var start = 0;
        for (var end = text.IndexOf('\n'); end >= 0; end = text.IndexOf('\n', start))
        {
            _lines.Add(_currentLine.Append(text, start, end - start).ToString());
            _currentLine.Clear();
            start = end + 1;
        }

        _currentLine.Append(text, start, text.Length - start);
        return true;
    }

    /// <summary>Returns the lines written so far, including an unfinished one.</summary>
    public string[] ToLines() => _currentLine.Length == 0 ? [.. _lines] : [.. _lines, _currentLine.ToString()];
}
