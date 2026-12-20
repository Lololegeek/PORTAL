using Portal.GMod.Entities.Model;

namespace Portal.Core.Maps;

/// <summary>Reads entities written as <c>{ "key" "value" ... }</c> blocks.</summary>
internal static class EntityTextParser
{
    /// <exception cref="InvalidDataException">The text is not a list of blocks.</exception>
    public static IReadOnlyList<MapEntity> Parse(string text)
    {
        var entities = new List<MapEntity>();
        var index = 0;
        while (SkipSpaces(text, ref index))
        {
            Expect(text, ref index, '{');
            var pairs = new List<KeyValuePair<string, string>>();
            while (SkipSpaces(text, ref index) && text[index] != '}')
            {
                var key = ReadQuoted(text, ref index);
                SkipSpaces(text, ref index);
                pairs.Add(new(key, ReadQuoted(text, ref index)));
            }

            Expect(text, ref index, '}');
            entities.Add(new MapEntity(pairs));
        }

        return entities;
    }

    /// <returns>Whether text remains.</returns>
    private static bool SkipSpaces(string text, ref int index)
    {
        while (index < text.Length && char.IsWhiteSpace(text[index]))
        {
            index++;
        }

        return index < text.Length;
    }

    private static void Expect(string text, ref int index, char expected)
    {
        if (index >= text.Length || text[index] != expected)
        {
            throw new InvalidDataException($"Expected '{expected}' at character {index} of the entities.");
        }

        index++;
    }

    private static string ReadQuoted(string text, ref int index)
    {
        Expect(text, ref index, '"');
        var end = text.IndexOf('"', index);
        if (end < 0)
        {
            throw new InvalidDataException($"Unterminated text at character {index} of the entities.");
        }

        var value = text[index..end];
        index = end + 1;
        return value;
    }
}
