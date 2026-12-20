namespace Portal.GMod.Syntax;

/// <summary>
/// Makes <c>module(...)</c> change the global variables of the rest of the block, as it does in Lua 5.1. Lua 5.2
/// keeps them in a variable named <c>_ENV</c>, so the statement becomes <c>local portal_module, _ENV = nil, module(...) or _ENV</c>.
/// In Lua-CSharp 0.5.8, functions do not see <c>_ENV</c> when it is the first local variable of its function, so
/// another one comes first.
/// </summary>
internal static class ModuleRewriter
{
    private const string ModuleName = "module";

    /// <summary>Changes the tokens of each statement. Files that define their own <c>module</c> stay the same.</summary>
    public static void Rewrite(List<Token> tokens)
    {
        if (DefinesModule(tokens))
        {
            return;
        }

        for (var i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] is { Kind: TokenKind.Name, Text: ModuleName }
                && StartsStatement(tokens, i)
                && FindCallEnd(tokens, i + 1) is { } end)
            {
                tokens[i] = tokens[i] with { Output = $"local portal_module, _ENV = nil, {tokens[i].Output}" };
                tokens[end] = tokens[end] with { Output = $"{tokens[end].Output} or _ENV " };
                i = end;
            }
        }
    }

    private static bool DefinesModule(List<Token> tokens)
    {
        for (var i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] is { Kind: TokenKind.Name, Text: ModuleName }
                && (FindPrevious(tokens, i) is { } previous
                    && (previous.IsKeyword("function") || previous.IsKeyword("local"))))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Whether the token before a name ends a statement, rather than being part of an expression.</summary>
    private static bool StartsStatement(List<Token> tokens, int index) => FindPrevious(tokens, index) switch
    {
        null => true,
        { Kind: TokenKind.Symbol, Text: ")" or "}" or "]" or ";" or "..." } => true,
        { Kind: TokenKind.Symbol } => false,
        { Kind: TokenKind.Keyword, Text: "end" or "do" or "then" or "else" or "repeat" or "nil" or "true" or "false" } =>
            true,
        { Kind: TokenKind.Keyword } => false,
        _ => true,
    };

    private static Token? FindPrevious(List<Token> tokens, int index)
    {
        for (var i = index - 1; i >= 0; i--)
        {
            if (tokens[i].Kind != TokenKind.Trivia)
            {
                return tokens[i];
            }
        }

        return null;
    }

    /// <summary>Finds the last token of the arguments: a string or a closing parenthesis.</summary>
    private static int? FindCallEnd(List<Token> tokens, int start)
    {
        var depth = 0;
        for (var i = start; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token.Kind == TokenKind.Trivia)
            {
                continue;
            }

            if (depth == 0 && !token.IsSymbol("("))
            {
                return token.Kind == TokenKind.String ? i : null;
            }

            if (token.IsSymbol("("))
            {
                depth++;
            }
            else if (token.IsSymbol(")") && --depth == 0)
            {
                return i;
            }
        }

        return null;
    }
}
