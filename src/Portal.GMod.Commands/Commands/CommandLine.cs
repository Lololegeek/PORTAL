using System.Text;

namespace Portal.GMod.Commands.Commands;

/// <summary>A command with its arguments.</summary>
/// <param name="Name">The name of the command.</param>
/// <param name="Arguments">The arguments, without quotes.</param>
/// <param name="ArgumentText">The arguments as they were written.</param>
public sealed record CommandLine(string Name, IReadOnlyList<string> Arguments, string ArgumentText)
{
    /// <summary>Creates a command from separate arguments, which are quoted when needed.</summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="arguments">The arguments.</param>
    public static CommandLine Create(string name, IReadOnlyList<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        return new CommandLine(name, arguments, string.Join(' ', arguments.Select(Quote)));
    }

    /// <summary>Reads the commands of a text. A line break or a semicolon outside quotes separates them.</summary>
    /// <param name="text">The text.</param>
    public static IReadOnlyList<CommandLine> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var commands = new List<CommandLine>();
        var start = 0;
        var isQuoted = false;
        for (var i = 0; i <= text.Length; i++)
        {
            if (i == text.Length || text[i] == '\n' || (text[i] == ';' && !isQuoted))
            {
                if (ParseCommand(text[start..i].Trim()) is { } command)
                {
                    commands.Add(command);
                }

                start = i + 1;
                isQuoted = false;
            }
            else if (text[i] == '"')
            {
                isQuoted = !isQuoted;
            }
        }

        return commands;
    }

    private static CommandLine? ParseCommand(string text)
    {
        var words = new List<string>();
        var argumentStart = text.Length;
        for (var i = 0; i < text.Length;)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                i++;
                continue;
            }

            if (words.Count == 1)
            {
                argumentStart = i;
            }

            words.Add(ReadWord(text, ref i));
        }

        return words.Count == 0 ? null : new CommandLine(words[0], words[1..], text[Math.Min(argumentStart, text.Length)..]);
    }

    private static string ReadWord(string text, ref int index)
    {
        var word = new StringBuilder();
        var isQuoted = text[index] == '"';
        if (isQuoted)
        {
            index++;
        }

        while (index < text.Length && (isQuoted ? text[index] != '"' : !char.IsWhiteSpace(text[index]) && text[index] != '"'))
        {
            word.Append(text[index++]);
        }

        if (isQuoted && index < text.Length)
        {
            index++;
        }

        return word.ToString();
    }

    private static string Quote(string argument) =>
        argument.Length == 0 || argument.Any(char.IsWhiteSpace) ? $"\"{argument}\"" : argument;
}
