namespace Portal.Core.Servers;

/// <summary>
/// Reads the KeyValues text of Source: quoted or bare keys, values and <c>{ }</c> blocks, with <c>//</c> comments.
/// Conditions such as <c>[$WIN32]</c> are not supported.
/// </summary>
internal static class KeyValuesParser
{
    /// <summary>Reads the first block of a text: its name and its values. Nested blocks are skipped.</summary>
    /// <exception cref="InvalidDataException">The text is not KeyValues.</exception>
    public static (string Name, IReadOnlyDictionary<string, string> Values) ParseRoot(string text)
    {
        var tokens = Tokenize(text).GetEnumerator();
        var name = Next(tokens) ?? throw new InvalidDataException("The text is empty.");
        if (Next(tokens) != "{")
        {
            throw new InvalidDataException($"Expected '{{' after '{name}'.");
        }

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        while (Next(tokens) is { } key && key != "}")
        {
            var value = Next(tokens) ?? throw new InvalidDataException($"The key '{key}' has no value.");
            if (value == "{")
            {
                SkipBlock(tokens);
            }
            else
            {
                values.TryAdd(key, value);
            }
        }

        return (name, values);
    }

    private static string? Next(IEnumerator<string> tokens) => tokens.MoveNext() ? tokens.Current : null;

    private static void SkipBlock(IEnumerator<string> tokens)
    {
        for (var depth = 1; depth > 0;)
        {
            var token = Next(tokens) ?? throw new InvalidDataException("A block is not closed.");
            depth += token switch { "{" => 1, "}" => -1, _ => 0 };
        }
    }

    /// <summary>Braces are tokens of their own, even when quoted text would look the same.</summary>
    private static IEnumerable<string> Tokenize(string text)
    {
        var index = 0;
        while (index < text.Length)
        {
            var character = text[index];
            if (char.IsWhiteSpace(character))
            {
                index++;
            }
            else if (character == '/' && index + 1 < text.Length && text[index + 1] == '/')
            {
                index = text.IndexOf('\n', index) is var end and >= 0 ? end : text.Length;
            }
            else if (character is '{' or '}')
            {
                index++;
                yield return character.ToString();
            }
            else if (character == '"')
            {
                var end = text.IndexOf('"', index + 1);
                if (end < 0)
                {
                    throw new InvalidDataException("A quoted text is not closed.");
                }

                yield return text[(index + 1)..end];
                index = end + 1;
            }
            else
            {
                var start = index;
                while (index < text.Length && !char.IsWhiteSpace(text[index]) && text[index] is not ('{' or '}' or '"'))
                {
                    index++;
                }

                yield return text[start..index];
            }
        }
    }
}
