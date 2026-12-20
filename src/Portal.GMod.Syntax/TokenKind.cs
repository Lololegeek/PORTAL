namespace Portal.GMod.Syntax;

/// <summary>The categories of tokens the translator distinguishes.</summary>
internal enum TokenKind
{
    /// <summary>White space and comments.</summary>
    Trivia,

    /// <summary>An identifier.</summary>
    Name,

    /// <summary>A reserved word, including operators such as <c>and</c>.</summary>
    Keyword,

    /// <summary>A number.</summary>
    Number,

    /// <summary>A quoted or long string.</summary>
    String,

    /// <summary>Punctuation and operators.</summary>
    Symbol,
}
