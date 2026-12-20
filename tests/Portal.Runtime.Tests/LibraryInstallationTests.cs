using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Tests;

public sealed class LibraryInstallationTests
{
    private static readonly DelegateLibrary _library = new(context =>
    {
        context.Compile("library", "answer = 0 for i = 1, 42 do answer = answer + 1 end " + new string(' ', 500)).Invoke();
        context.Register("write", arguments =>
        {
            context.Write(arguments.GetString(0));
            return [];
        });
    });

    /// <summary>The limits protect against scripts, so they must not prevent libraries from loading.</summary>
    [Fact]
    public void Script_limits_do_not_apply_to_libraries()
    {
        var limits = LuaExecutionLimits.Default with { MaxInstructions = 50, MaxSourceLength = 100 };
        using var runtime = RuntimeFixture.Create(limits, _library);

        Assert.Equal([ScriptValue.FromNumber(42)], runtime.Run("test.lua", "return answer").ReturnValues);
        Assert.Equal(LuaErrorKind.Syntax, runtime.Run("test.lua", new string(' ', 101)).Error?.Kind);
    }

    [Fact]
    public void Text_without_a_line_break_continues_the_line()
    {
        using var runtime = RuntimeFixture.Create(null, _library);

        Assert.Equal(["ab", "c"], runtime.Run("test.lua", "write('a') write('b\\nc')").Output);
    }
}
