using System.Buffers;

namespace Portal.GMod.Syntax;

/// <summary>
/// Splits GLua source into tokens. It accepts malformed strings and symbols unchanged, and leaves the engine to
/// report them.
/// </summary>
internal sealed class GLuaLexer(string scriptName, string source)
{
    private static readonly HashSet<string> _keywords = new(StringComparer.Ordinal)
    {
        "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "goto", "if", "in", "local",
        "nil", "not", "or", "repeat", "return", "then", "true", "until", "while",
    };

    /// <summary>Symbols of several characters, longest first.</summary>
    private static readonly string[] _compoundSymbols = ["...", "..", "==", "~=", "<=", ">=", "::"];

    /// <summary>The only macro of GLua, and what Garry's Mod replaces it with.</summary>
    private const string BaseClassMacro = "DEFINE_BASECLASS";

    private const string BaseClassDeclaration = "local BaseClass = baseclass.Get";

    private static readonly SearchValues<char> _lineBreak = SearchValues.Create("\n");

    private readonly List<Token> _tokens = [];
    private int _position;
    private int _line = 1;

    public List<Token> ReadAll()
    {
        // Lua ignores a first line starting with '#', such as a Unix shebang.
        if (source.StartsWith('#'))
        {
            SkipLineComment();
        }

        while (_position < source.Length)
        {
            ReadToken();
        }

        return _tokens;
    }

    private void ReadToken()
    {
        var current = source[_position];
        if (char.IsWhiteSpace(current))
        {
            ReadRun(TokenKind.Trivia, char.IsWhiteSpace);
        }
        else if (IsNameStart(current))
        {
            ReadName();
        }
        else if (char.IsAsciiDigit(current) || (current == '.' && char.IsAsciiDigit(Peek(1))))
        {
            ReadNumber();
        }
        else if (current is '"' or '\'')
        {
            ReadQuotedString(current);
        }
        else if (current == '[' && TryFindLongBracketEnd(_position, out var end))
        {
            Emit(TokenKind.String, end);
        }
        else if (Matches("--"))
        {
            SkipLuaComment();
        }
        else if (Matches("//"))
        {
            SkipLineComment();
        }
        else if (Matches("/*"))
        {
            SkipBlockComment();
        }
        else
        {
            ReadSymbol();
        }
    }

    private void ReadName()
    {
        var end = _position;
        while (end < source.Length && (IsNameStart(source[end]) || char.IsAsciiDigit(source[end])))
        {
            end++;
        }

        var name = source[_position..end];
        if (name == BaseClassMacro)
        {
            Emit(TokenKind.Name, end, name, BaseClassDeclaration);
            return;
        }

        Emit(_keywords.Contains(name) ? TokenKind.Keyword : TokenKind.Name, end);
    }

    private void ReadNumber()
    {
        var isHexadecimal = source[_position] == '0' && Peek(1) is 'x' or 'X';
        var end = _position;
        while (end < source.Length && (char.IsAsciiLetterOrDigit(source[end]) || source[end] == '.'))
        {
            var isExponent = isHexadecimal ? source[end] is 'p' or 'P' : source[end] is 'e' or 'E';
            end++;
            if (isExponent && end < source.Length && source[end] is '+' or '-')
            {
                end++;
            }
        }

        Emit(TokenKind.Number, end);
    }

    private void ReadQuotedString(char quote)
    {
        var end = _position + 1;
        while (end < source.Length && source[end] != quote && source[end] != '\n')
        {
            // After \z, Lua skips white space, line breaks included.
            if (source[end] == '\\' && end + 1 < source.Length && source[end + 1] == 'z')
            {
                end += 2;
                while (end < source.Length && char.IsWhiteSpace(source[end]))
                {
                    end++;
                }
            }
            else if (source[end] == '\\')
            {
                // An escaped Windows line break has two characters.
                end += source.AsSpan(end).StartsWith("\\\r\n") ? 3 : 2;
            }
            else
            {
                end++;
            }
        }

        var includesQuote = end < source.Length && source[end] == quote;
        Emit(TokenKind.String, Math.Min(includesQuote ? end + 1 : end, source.Length));
    }

    private void ReadSymbol()
    {
        if (Matches("!="))
        {
            Emit(TokenKind.Symbol, _position + 2, "~=", "~=");
        }
        else if (Matches("!"))
        {
            EmitKeywordOperator(1, "not");
        }
        else if (Matches("&&"))
        {
            EmitKeywordOperator(2, "and");
        }
        else if (Matches("||"))
        {
            EmitKeywordOperator(2, "or");
        }
        else
        {
            var length = Array.Find(_compoundSymbols, Matches)?.Length ?? 1;
            Emit(TokenKind.Symbol, _position + length);
        }
    }

    private void EmitKeywordOperator(int length, string keyword) =>
        Emit(TokenKind.Keyword, _position + length, keyword, $" {keyword} ");

    private void SkipLuaComment()
    {
        if (TryFindLongBracketEnd(_position + 2, out var end))
        {
            EmitComment(end);
        }
        else
        {
            SkipLineComment();
        }
    }

    private void SkipLineComment()
    {
        var length = source.AsSpan(_position).IndexOfAny(_lineBreak);
        EmitComment(length < 0 ? source.Length : _position + length);
    }

    private void SkipBlockComment()
    {
        var end = source.IndexOf("*/", _position + 2, StringComparison.Ordinal);
        if (end < 0)
        {
            throw GLuaSyntaxError.Create(scriptName, _line, "unfinished comment near '/*'");
        }

        EmitComment(end + 2);
    }

    /// <summary>Replaces a comment with a space and its line breaks, which keeps the line numbers.</summary>
    private void EmitComment(int end)
    {
        var lineBreaks = source.AsSpan(_position, end - _position).Count('\n');
        Emit(TokenKind.Trivia, end, " ", " " + new string('\n', lineBreaks));
    }

    private void ReadRun(TokenKind kind, Func<char, bool> belongs)
    {
        var end = _position;
        while (end < source.Length && belongs(source[end]))
        {
            end++;
        }

        Emit(kind, end);
    }

    private void Emit(TokenKind kind, int end)
    {
        var text = source[_position..end];
        Emit(kind, end, text, text);
    }

    private void Emit(TokenKind kind, int end, string text, string output)
    {
        _tokens.Add(new Token(kind, text, output, _line));
        _line += source.AsSpan(_position, end - _position).Count('\n');
        _position = end;
    }

    /// <summary>Finds the end of a long bracket such as <c>[==[ text ]==]</c>.</summary>
    private bool TryFindLongBracketEnd(int start, out int end)
    {
        end = start;
        if (start >= source.Length || source[start] != '[')
        {
            return false;
        }

        var contents = start + 1;
        while (contents < source.Length && source[contents] == '=')
        {
            contents++;
        }

        if (contents >= source.Length || source[contents] != '[')
        {
            return false;
        }

        var closing = $"]{new string('=', contents - start - 1)}]";
        var index = source.IndexOf(closing, contents + 1, StringComparison.Ordinal);
        if (index < 0)
        {
            throw GLuaSyntaxError.Create(scriptName, _line, $"unfinished long string or comment ('{closing}' expected)");
        }

        end = index + closing.Length;
        return true;
    }

    private bool Matches(string text) => source.AsSpan(_position).StartsWith(text, StringComparison.Ordinal);

    private char Peek(int offset) => _position + offset < source.Length ? source[_position + offset] : '\0';

    /// <summary>LuaJIT accepts every byte above 127 in names.</summary>
    private static bool IsNameStart(char character) =>
        char.IsAsciiLetter(character) || character == '_' || character > 127;
}
