namespace Portal.GMod.Syntax;

/// <summary>A token, already expressed in standard Lua.</summary>
/// <param name="Kind">The category.</param>
/// <param name="Text">The standard Lua spelling, such as <c>and</c> for <c>&amp;&amp;</c>.</param>
/// <param name="Output">The text to write, which includes any separating spaces.</param>
/// <param name="Line">The one-based line of the first character.</param>
internal readonly record struct Token(TokenKind Kind, string Text, string Output, int Line)
{
    public bool IsKeyword(string text) => Kind == TokenKind.Keyword && Text == text;

    public bool IsSymbol(string text) => Kind == TokenKind.Symbol && Text == text;
}
