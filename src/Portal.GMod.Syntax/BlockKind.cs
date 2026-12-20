namespace Portal.GMod.Syntax;

/// <summary>The kinds of blocks that matter to <c>continue</c>.</summary>
internal enum BlockKind
{
    /// <summary>The part of a <c>while</c> or <c>for</c> loop before its <c>do</c>.</summary>
    LoopHeader,

    /// <summary>The body of a <c>while</c> or <c>for</c> loop.</summary>
    Loop,

    /// <summary>The body of a <c>repeat</c> loop.</summary>
    Repeat,

    /// <summary>The body of a function.</summary>
    Function,

    /// <summary>Any other block.</summary>
    Other,
}
