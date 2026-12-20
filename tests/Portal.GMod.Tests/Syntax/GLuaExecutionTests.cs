namespace Portal.GMod.Tests.Syntax;

/// <summary>Runs GLua syntax through the whole runtime.</summary>
public sealed class GLuaExecutionTests
{
    [Fact]
    public void Operators_keep_their_precedence()
    {
        const string Source = """
            local a, b = true, false
            print(a && !b, b || a, !a == b, 1 != 2, !(a && b) || error("not short-circuited"))
            """;

        Assert.Equal(["true\ttrue\ttrue\ttrue\ttrue"], GModFixture.Output(Source));
    }

    [Theory]
    [InlineData("for i = 1, 4 do if i % 2 == 0 then continue end print(i) end")]
    [InlineData("for _, i in ipairs({ 1, 2, 3 }) do if i == 2 then continue end local x = i print(x) end")]
    [InlineData("local i = 0 while i < 4 do i = i + 1 if i % 2 == 0 then continue end print(i) end")]
    [InlineData("local i = 0 repeat i = i + 1 if i % 2 == 0 then continue end print(i) until i >= 4")]
    public void Continue_skips_to_the_next_iteration(string source)
    {
        Assert.Equal(["1", "3"], GModFixture.Output(source));
    }

    [Fact]
    public void Continue_targets_the_innermost_loop()
    {
        const string Source = """
            for i = 1, 2 do
                for j = 1, 3 do
                    if j == 2 then continue end
                    print(i, j)
                end
                if i == 1 then continue end
                print("end", i)
            end
            """;

        Assert.Equal(["1\t1", "1\t3", "2\t1", "2\t3", "end\t2"], GModFixture.Output(Source));
    }

    [Fact]
    public void Body_may_end_with_return_or_break()
    {
        const string Source = """
            local function find() for i = 1, 5 do if i < 3 then continue end return i end end
            print(find())
            for i = 1, 5 do if i < 4 then continue end print(i) break end
            """;

        Assert.Equal(["3", "4"], GModFixture.Output(Source));
    }

    [Fact]
    public void Closures_still_capture_one_variable_per_iteration()
    {
        const string Source = """
            local t = {}
            for i = 1, 3 do if i == 2 then continue end local n = i * 10 t[#t + 1] = function() return n end end
            print(t[1](), t[2]())
            """;

        Assert.Equal(["10\t30"], GModFixture.Output(Source));
    }

    [Fact]
    public void Loop_inside_a_loop_header_is_independent()
    {
        const string Source = """
            for _, v in ipairs((function() local r = {} for i = 1, 3 do if i == 2 then continue end r[#r + 1] = i end return r end)()) do
                if v == 1 then continue end
                print(v)
            end
            """;

        Assert.Equal(["3"], GModFixture.Output(Source));
    }

    [Fact]
    public void Lua_52_labels_named_continue_still_work()
    {
        Assert.Equal(["1", "3"], GModFixture.Output(
            "for i = 1, 3 do if i == 2 then goto continue end print(i) ::continue:: end"));
    }

    [Fact]
    public void Error_lines_match_the_original_source()
    {
        using var fixture = new GModFixture();

        var result = fixture.Run("/* a\nb */\n// c\nfor i = 1, 2 do\nif !x then continue end\nend\nerror('boom')");

        Assert.Equal(7, result.Error?.Line);
    }
}
