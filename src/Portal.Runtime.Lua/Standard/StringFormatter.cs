using System.Globalization;
using System.Text;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Standard;

/// <summary>Implements <c>string.format</c>. The version of the engine ignores several C rules.</summary>
/// <param name="toString">The <c>tostring</c> function.</param>
internal sealed class StringFormatter(ILuaFunction toString)
{
    public ScriptValue[] Format(HostCallArguments arguments)
    {
        var template = arguments.GetString(0);
        var output = new StringBuilder();
        var position = 0;
        var argument = 0;
        while (position < template.Length)
        {
            var percent = template.IndexOf('%', position);
            if (percent < 0)
            {
                break;
            }

            output.Append(template, position, percent - position);
            if (percent + 1 < template.Length && template[percent + 1] == '%')
            {
                output.Append('%');
                position = percent + 2;
                continue;
            }

            var specification = FormatSpecification.Parse(template, percent)
                ?? throw InvalidOption(template[percent..Math.Min(percent + 2, template.Length)]);
            output.Append(Convert(specification, arguments, ++argument));
            position = percent + specification.Length;
        }

        output.Append(template, position, template.Length - position);
        return [ScriptValue.FromByteString(output.ToString())];
    }

    private string Convert(FormatSpecification specification, HostCallArguments arguments, int index)
    {
        if (index >= arguments.Count)
        {
            throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                string.Create(CultureInfo.InvariantCulture, $"bad argument #{index + 1} to 'format' (no value)"));
        }

        return specification.Conversion switch
        {
            'd' or 'i' => NumberFormatter.FormatInteger(specification, arguments.GetNumber(index)),
            'u' or 'x' or 'X' or 'o' => NumberFormatter.FormatUnsigned(specification, arguments.GetNumber(index)),
            'f' or 'F' or 'e' or 'E' or 'g' or 'G' =>
                NumberFormatter.FormatFloat(specification, arguments.GetNumber(index)),
            'c' => specification.Pad(((char)((long)arguments.GetNumber(index) & 0xFF)).ToString()),
            'q' => Quote(arguments.GetString(index)),
            's' => FormatText(specification, arguments[index]),
            _ => throw InvalidOption("%" + specification.Conversion),
        };
    }

    private string FormatText(FormatSpecification specification, ScriptValue value)
    {
        if (!value.TryGetByteString(out var text))
        {
            toString.Invoke(value)[0].TryGetByteString(out text);
        }

        text ??= string.Empty;
        return specification.Pad(specification.Precision is { } length && length < text.Length ? text[..length] : text);
    }

    /// <summary>Writes a string literal that Lua reads back unchanged.</summary>
    private static string Quote(string text)
    {
        var output = new StringBuilder("\"", text.Length + 2);
        for (var i = 0; i < text.Length; i++)
        {
            var character = text[i];
            if (character is '"' or '\\' or '\n')
            {
                output.Append('\\').Append(character);
            }
            else if (char.IsAscii(character) && char.IsControl(character))
            {
                // Three digits prevent a digit that follows from becoming part of the escape.
                var isBeforeDigit = i + 1 < text.Length && char.IsAsciiDigit(text[i + 1]);
                output.Append('\\').Append(((int)character).ToString(
                    isBeforeDigit ? "D3" : "D",
                    CultureInfo.InvariantCulture));
            }
            else
            {
                output.Append(character);
            }
        }

        return output.Append('"').ToString();
    }

    private static LuaExecutionException InvalidOption(string option) =>
        new(LuaErrorKind.Runtime, $"invalid option '{option}' to 'format'");
}
