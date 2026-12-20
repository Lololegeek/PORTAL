namespace Portal.GMod.Syntax;

/// <summary>
/// Makes <c>goto</c> an ordinary name where it does not start a jump. LuaJIT, like Lua 5.2, jumps with
/// <c>goto label</c>, but it reads <c>goto</c> anywhere else as a name, as in <c>ulx.goto</c>; Lua 5.2 always reserves it.
/// Those names are renamed everywhere, so the references within one file stay consistent.
/// </summary>
internal static class GotoRewriter
{
    private const string Keyword = "goto";
    private const string Replacement = "glua_goto";

    /// <summary>Changes the reserved word into a name. Only the spelling changes, so line numbers stay the same.</summary>
    public static void Rewrite(List<Token> tokens)
    {
        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token is not { Kind: TokenKind.Keyword, Text: Keyword }
                || !token.Output.EndsWith(Keyword, StringComparison.Ordinal)
                || StartsJump(tokens, i))
            {
                continue;
            }

            tokens[i] = token with
            {
                Kind = TokenKind.Name,
                Text = Replacement,
                Output = string.Concat(token.Output.AsSpan(0, token.Output.Length - Keyword.Length), Replacement),
            };
        }
    }

    /// <summary>A jump is <c>goto</c> followed by a label name, and not a field such as <c>t.goto</c>.</summary>
    private static bool StartsJump(List<Token> tokens, int index)
    {
        var previous = Significant(tokens, index, -1);
        if (previous is { } before && (before.IsSymbol(".") || before.IsSymbol(":")))
        {
            return false;
        }

        // GLua reads continue as a keyword, but Lua 5.2 code also names labels continue.
        return Significant(tokens, index, 1) is { } next && (next.Kind == TokenKind.Name || next.IsKeyword("continue"));
    }

    private static Token? Significant(List<Token> tokens, int index, int step)
    {
        for (var i = index + step; i >= 0 && i < tokens.Count; i += step)
        {
            if (tokens[i].Kind != TokenKind.Trivia)
            {
                return tokens[i];
            }
        }

        return null;
    }
}
