using System.Globalization;

namespace Portal.GMod.Syntax;

/// <summary>
/// Replaces <c>continue</c> with a jump to the end of the loop body. A loop that uses it becomes
/// <c>while x do do ... goto label ... end ::label:: end</c>: the inner block lets the body end with
/// <c>return</c> and keeps its local variables out of the label's scope.
/// </summary>
internal sealed class ContinueRewriter(string scriptName, List<Token> tokens)
{
    private const string ContinueName = "continue";

    private readonly List<string> _output = new(tokens.Count);
    private readonly Stack<Block> _blocks = new();
    private Token _previous;
    private int _labelCount;

    public List<string> Rewrite()
    {
        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token.Kind == TokenKind.Keyword)
            {
                RewriteKeyword(token, i);
            }
            else if (IsContinueStatement(token))
            {
                RewriteContinue(token);
            }
            else
            {
                _output.Add(token.Output);
            }

            if (token.Kind != TokenKind.Trivia)
            {
                _previous = token;
            }
        }

        return _output;
    }

    private void RewriteKeyword(Token token, int index)
    {
        switch (token.Text)
        {
            case "while" or "for":
                _blocks.Push(new Block(BlockKind.LoopHeader));
                break;
            case "do":
                OpenDoBlock();
                break;
            case "repeat":
                _blocks.Push(new Block(BlockKind.Repeat) { OpeningPart = _output.Count });
                break;
            case "function":
                _blocks.Push(new Block(BlockKind.Function));
                break;
            case "if":
                _blocks.Push(new Block(BlockKind.Other));
                break;
            case "local" when _blocks.TryPeek(out var block) && block.Kind == BlockKind.Repeat:
                CollectLocals(block, index + 1);
                break;
            case "end" or "until":
                CloseBlock(index);
                break;
        }

        _output.Add(token.Output);
    }

    private void OpenDoBlock()
    {
        if (_blocks.TryPeek(out var header) && header.Kind == BlockKind.LoopHeader)
        {
            header.Kind = BlockKind.Loop;
            header.OpeningPart = _output.Count;
        }
        else
        {
            _blocks.Push(new Block(BlockKind.Other));
        }
    }

    private void CloseBlock(int index)
    {
        // An unmatched keyword is a syntax error, which the engine reports.
        if (!_blocks.TryPop(out var block) || block.Label is null)
        {
            return;
        }

        if (block.Kind == BlockKind.Repeat && block.Locals.Overlaps(ConditionScanner.FindNames(tokens, index + 1)))
        {
            throw GLuaSyntaxError.Create(
                scriptName,
                block.ContinueLine,
                "PORTAL does not support 'continue' in a repeat loop whose condition uses a local variable of its body");
        }

        _output[block.OpeningPart] += " do ";
        _output.Add($" end ::{block.Label}:: ");
    }

    private void RewriteContinue(Token token)
    {
        var loop = FindEnclosingLoop()
            ?? throw GLuaSyntaxError.Create(scriptName, token.Line, "'continue' is not inside a loop");
        if (loop.Label is null)
        {
            loop.Label = string.Create(CultureInfo.InvariantCulture, $"portal_continue_{++_labelCount}");
            loop.ContinueLine = token.Line;
        }

        _output.Add($" goto {loop.Label} ");
    }

    private Block? FindEnclosingLoop()
    {
        foreach (var block in _blocks)
        {
            if (block.Kind is BlockKind.Loop or BlockKind.Repeat)
            {
                return block;
            }

            if (block.Kind == BlockKind.Function)
            {
                return null;
            }
        }

        return null;
    }

    /// <summary>Leaves fields and labels named <c>continue</c> alone, for code written for Lua 5.2.</summary>
    private bool IsContinueStatement(Token token) =>
        token is { Kind: TokenKind.Name, Text: ContinueName }
        && !_previous.IsSymbol(".")
        && !_previous.IsSymbol(":")
        && !_previous.IsSymbol("::")
        && !_previous.IsKeyword("goto");

    private void CollectLocals(Block block, int start)
    {
        foreach (var token in tokens.Skip(start).Where(token => token.Kind != TokenKind.Trivia))
        {
            if (token.Kind == TokenKind.Name)
            {
                block.Locals.Add(token.Text);
            }
            else if (!token.IsSymbol(",") && !token.IsKeyword("function"))
            {
                return;
            }
        }
    }
}
