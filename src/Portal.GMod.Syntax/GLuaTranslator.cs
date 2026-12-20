using System.Text;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Syntax;

/// <summary>
/// Translates the GLua syntax extensions to Lua 5.2: <c>!=</c>, <c>!</c>, <c>&amp;&amp;</c>, <c>||</c>,
/// <c>//</c>, <c>/* */</c>, <c>continue</c>, <c>goto</c> used as a name, <c>module</c>
/// and <c>DEFINE_BASECLASS</c>. Line numbers do not change. Anything else is left as is,
/// so the engine reports the remaining syntax errors.
/// </summary>
public sealed class GLuaTranslator : ILuaSourceTransformer
{
    /// <inheritdoc />
    public string Transform(string name, string source)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(source);

        var tokens = new GLuaLexer(name, source).ReadAll();
        ModuleRewriter.Rewrite(tokens);
        GotoRewriter.Rewrite(tokens);
        var output = new StringBuilder(source.Length + 64);
        foreach (var part in new ContinueRewriter(name, tokens).Rewrite())
        {
            output.Append(part);
        }

        return output.ToString();
    }
}
