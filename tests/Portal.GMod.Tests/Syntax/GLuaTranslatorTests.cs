using Portal.GMod.Syntax;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Syntax;

public sealed class GLuaTranslatorTests
{
    private static string Translate(string source) => new GLuaTranslator().Transform("test.lua", source);

    [Theory]
    [InlineData("a!=b", "a~=b")]
    [InlineData("a&&b||!c", "a and b or  not c")]
    [InlineData("a // b\nc", "a  \nc")]
    [InlineData("a //[[ b\nc", "a  \nc")]
    [InlineData("a /* b\n\n */ c", "a  \n\n c")]
    [InlineData("a --[[ b\n ]] c", "a  \n c")]
    [InlineData("a --[==[ ]] \n ]==] c", "a  \n c")]
    [InlineData("a/b", "a/b")]
    [InlineData("function ulx.goto(p) return goto end", "function ulx.glua_goto(p) return glua_goto end")]
    [InlineData("local t = {goto = 1}", "local t = {glua_goto = 1}")]
    [InlineData("for i = 1, 2 do goto skip ::skip:: end", "for i = 1, 2 do goto skip ::skip:: end")]
    [InlineData("t.goto = f(goto)", "t.glua_goto = f(glua_goto)")]
    [InlineData("#!/usr/bin/lua it's\nreturn 1", " \nreturn 1")]
    public void Operators_and_comments_become_standard_lua(string source, string expected)
    {
        Assert.Equal(expected, Translate(source));
    }

    [Theory]
    [InlineData("'a != b && c // d /* e */ !f continue'")]
    [InlineData("\"it's \\\" // \\\\\"")]
    [InlineData("[[ a // b ]=] \n != ]]")]
    [InlineData("[=[ ]] // ]=]")]
    [InlineData("'line \\\n // continued'")]
    [InlineData("'line \\\r\n // continued'")]
    [InlineData("'skip \\z  \n  // spaces'")]
    [InlineData("0x1p-4 + 1e+5 + .5 + 3..'x'")]
    public void Literals_are_untouched(string source)
    {
        Assert.Equal(source, Translate(source));
    }

    [Fact]
    public void Standard_lua_is_unchanged()
    {
        const string Source = "for i = 1, 2 do while x do repeat local a = t[i] until a ~= 1 end end";

        Assert.Equal(Source, Translate(Source));
    }

    [Theory]
    [InlineData("x = 1\n/* never closed", 2, "unfinished")]
    [InlineData("\n\nx = [[ never closed", 3, "unfinished")]
    [InlineData("\ncontinue", 2, "not inside a loop")]
    [InlineData("while true do\nlocal f = function() continue end end", 2, "not inside a loop")]
    [InlineData("repeat local done = f()\nif x then continue end until done", 2, "does not support")]
    public void Errors_name_the_line(string source, int line, string message)
    {
        var error = Assert.Throws<LuaExecutionException>(() => Translate(source)).Error;

        Assert.Equal(LuaErrorKind.Syntax, error.Kind);
        Assert.Equal(line, error.Line);
        Assert.StartsWith($"test.lua:{line}: ", error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("other.done")]
    [InlineData("f(x) done()")]
    [InlineData("#t > 1 and not x done = nil")]
    [InlineData("x == 'a' local done")]
    [InlineData("(function() return 1 end)() done()")]
    public void Repeat_condition_that_ignores_body_locals_is_accepted(string condition)
    {
        Assert.Contains("goto", Translate($"repeat local done continue until {condition}"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("done")]
    [InlineData("x == 1 and not done")]
    [InlineData("f(1, { done })")]
    [InlineData("(function() if a then return done end end)()")]
    [InlineData("a.b[c]:d 'e' .. done")]
    public void Repeat_condition_that_uses_a_body_local_is_refused(string condition)
    {
        Assert.Throws<LuaExecutionException>(() => Translate($"repeat local a1, done continue until {condition}"));
    }
}
