namespace Portal.GMod.Entities.Libraries;

/// <summary>Compares names with patterns where <c>*</c> stands for any text. Case does not matter.</summary>
internal static class ClassPattern
{
    public static bool IsMatch(string pattern, string text)
    {
        var parts = pattern.Split('*');
        if (parts.Length == 1)
        {
            return text.Equals(pattern, StringComparison.OrdinalIgnoreCase);
        }

        var (first, last) = (parts[0], parts[^1]);
        if (text.Length < first.Length + last.Length
            || !text.StartsWith(first, StringComparison.OrdinalIgnoreCase)
            || !text.EndsWith(last, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // Taking the first occurrence of each part leaves the most room for the next ones.
        var position = first.Length;
        var end = text.Length - last.Length;
        foreach (var part in parts[1..^1])
        {
            var index = text.IndexOf(part, position, end - position, StringComparison.OrdinalIgnoreCase);
            if (index < 0)
            {
                return false;
            }

            position = index + part.Length;
        }

        return true;
    }
}
