namespace Portal.GMod.Syntax;

/// <summary>A block being read by <see cref="ContinueRewriter"/>.</summary>
/// <param name="kind">The kind of block.</param>
internal sealed class Block(BlockKind kind)
{
    public BlockKind Kind { get; set; } = kind;

    /// <summary>The index of the output part that opens the body.</summary>
    public int OpeningPart { get; set; }

    /// <summary>The label to jump to, once a <c>continue</c> needs it.</summary>
    public string? Label { get; set; }

    /// <summary>The line of the first <c>continue</c>.</summary>
    public int ContinueLine { get; set; }

    /// <summary>The local variables declared directly in a <c>repeat</c> body.</summary>
    public HashSet<string> Locals { get; } = new(StringComparer.Ordinal);
}
