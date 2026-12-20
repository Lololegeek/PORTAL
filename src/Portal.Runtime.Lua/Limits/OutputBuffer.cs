namespace Portal.Runtime.Lua.Limits;

/// <summary>Captures output up to a maximum size.</summary>
internal sealed class OutputBuffer(int maxCharacters)
{
    private readonly List<string> _lines = [];
    private int _length;

    public bool TryWriteLine(string text)
    {
        if (text.Length >= maxCharacters - _length)
        {
            return false;
        }

        _length += text.Length + 1;
        _lines.AddRange(text.Split('\n'));
        return true;
    }

    public string[] ToLines() => [.. _lines];
}
