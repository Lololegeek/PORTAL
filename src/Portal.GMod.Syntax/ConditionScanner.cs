namespace Portal.GMod.Syntax;

/// <summary>Finds the variables an expression may use, without building a syntax tree.</summary>
internal static class ConditionScanner
{
    private static readonly HashSet<string> _binaryOperators = new(StringComparer.Ordinal)
    {
        "+", "-", "*", "/", "%", "^", "..", "==", "~=", "<", "<=", ">", ">=", "and", "or",
    };

    /// <summary>
    /// Returns the names in the expression starting at a token. The result may include names that are not
    /// variables, such as the keys of a table constructor, but never misses a variable.
    /// </summary>
    public static HashSet<string> FindNames(List<Token> tokens, int start)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var nesting = 0;
        var expectsOperand = true;
        var isMemberName = false;

        foreach (var token in tokens.Skip(start).Where(token => token.Kind != TokenKind.Trivia))
        {
            if (nesting == 0 && !isMemberName && !ContinuesExpression(token, expectsOperand))
            {
                break;
            }

            if (token.Kind == TokenKind.Name && !isMemberName)
            {
                names.Add(token.Text);
            }

            isMemberName = token.IsSymbol(".") || token.IsSymbol(":");
            nesting += GetNestingChange(token);
            expectsOperand = nesting == 0 && (isMemberName || IsOperator(token));
        }

        return names;
    }

    private static bool ContinuesExpression(Token token, bool expectsOperand) => expectsOperand
        ? token.Kind != TokenKind.Keyword || token.Text is "not" or "nil" or "true" or "false" or "function"
        : token.Kind == TokenKind.String
            || _binaryOperators.Contains(token.Text)
            || (token.Kind == TokenKind.Symbol && token.Text is "." or ":" or "(" or "[" or "{");

    private static bool IsOperator(Token token) =>
        token.Kind is TokenKind.Symbol or TokenKind.Keyword
        && (_binaryOperators.Contains(token.Text) || token.Text is "not" or "#");

    /// <summary>Brackets and blocks nest. <c>while</c> and <c>for</c> are counted by their <c>do</c>.</summary>
    private static int GetNestingChange(Token token) => token.Kind switch
    {
        TokenKind.Symbol when token.Text is "(" or "[" or "{" => 1,
        TokenKind.Symbol when token.Text is ")" or "]" or "}" => -1,
        TokenKind.Keyword when token.Text is "function" or "if" or "do" or "repeat" => 1,
        TokenKind.Keyword when token.Text is "end" or "until" => -1,
        _ => 0,
    };
}
