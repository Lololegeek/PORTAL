using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Json;

/// <summary>
/// The expected texts come from the Garry's Mod wiki and from the outputs quoted in the issues of
/// Facepunch/garrysmod-issues, except where a comment says otherwise.
/// </summary>
public sealed class TableToJsonTests
{
    [Theory]
    [InlineData("{}", "[]")]
    [InlineData("{1, 2, 3}", "[1.0,2.0,3.0]")]
    [InlineData("{[2] = 1, [3] = 2, [5] = 3}", """{"2":1.0,"3":2.0,"5":3.0}""")]
    [InlineData("{test = 5}", """{"test":5.0}""")]
    [InlineData("{['5'] = 'ok'}", """{"5":"ok"}""")]
    [InlineData("{[true] = 123}", """{"true":123.0}""")]
    [InlineData("{[math.huge] = 123}", """{"Infinity":123.0}""")]
    [InlineData("{1, math.huge, 0/0, 4}", "[1.0,null,null,4.0]")]
    [InlineData("{number = 0.0001}", """{"number":0.0001}""")]
    [InlineData("{[1927583650] = {'hello'}}", """{"1927583650":["hello"]}""")]
    [InlineData("{true, false}", "[true,false]")]
    public void Tables_have_the_documented_form(string table, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate($"util.TableToJSON({table})"));

    [Theory]
    [InlineData("Vector(1000, 20, 3)", "[1000 20 3]")]
    [InlineData("Vector(976, 78.5, 0.03125)", "[976 78.5 0.0313]")]
    [InlineData("Angle(0, 90, 0)", "{0 90 0}")]
    public void Vectors_and_angles_are_bracketed_text(string value, string expected) =>
        Assert.Equal($"[\"{expected}\"]", GModFixture.Evaluate($"util.TableToJSON({{{value}}})"));

    [Fact]
    public void Colors_are_plain_objects() => Assert.Equal(
        """{"r":255.0,"g":0.0,"b":0.0,"a":20.0}""",
        GModFixture.Evaluate("util.TableToJSON(Color(255, 0, 0, 20))"));

    // The layout follows the writer Garry's Mod uses, RapidJSON.
    [Theory]
    [InlineData("0", "0.0")]
    [InlineData("-0.5", "-0.5")]
    [InlineData("0.1 + 0.2", "0.30000000000000004")]
    [InlineData("0.000001", "0.000001")]
    [InlineData("0.0000001", "1e-7")]
    [InlineData("1.5e-9", "1.5e-9")]
    [InlineData("1e20", "100000000000000000000.0")]
    [InlineData("1e21", "1e21")]
    [InlineData("1.25e30", "1.25e30")]
    [InlineData("123456789.125", "123456789.125")]
    public void Numbers_keep_their_precision(string number, string expected) =>
        Assert.Equal($"[{expected}]", GModFixture.Evaluate($"util.TableToJSON({{{number}}})"));

    [Fact]
    public void Strings_are_escaped_without_changing_other_bytes() => Assert.Equal(
        """["a\"b\\c/d\n\t\u0001\u001Fé"]""",
        GModFixture.Evaluate("""util.TableToJSON({"a\"b\\c/d\n\t\1\31é"})"""));

    [Fact]
    public void Pretty_print_indents_with_tabs() => Assert.Equal(
        [
            "{",
            "\t\"neighbors\": [],",
            "\t\"Nodes\": [",
            "\t\t{",
            "\t\t\t\"Chunk\": 11.0",
            "\t\t}",
            "\t]",
            "}",
        ],
        GModFixture.Output("print(util.TableToJSON({neighbors = {}, Nodes = {{Chunk = 11}}}, true))"));

    [Theory]
    [InlineData("{a = print}", "[]")]
    [InlineData("{a = print, b = 1}", """{"b":1.0}""")]
    [InlineData("{[{}] = 1}", "[]")]
    [InlineData("{[Vector()] = 1, b = 2}", """{"b":2.0}""")]
    public void Entries_json_cannot_hold_are_skipped(string table, string expected) =>
        Assert.Equal(expected, GModFixture.Evaluate($"util.TableToJSON({table})"));

    [Fact]
    public void Table_that_contains_itself_is_an_error()
    {
        using var fixture = new GModFixture();

        var error = fixture.Run("local t = {} t.child = {parent = t} util.TableToJSON(t)").Error;

        Assert.Contains(
            "attempt to serialize structure with cyclic reference",
            error!.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Table_used_twice_is_not_a_cycle() => Assert.Equal(
        "[[1.0],[1.0]]",
        GModFixture.Evaluate("(function() local t = {1} return util.TableToJSON({t, t}) end)()"));

    [Fact]
    public void Deep_nesting_is_an_error_instead_of_a_crash()
    {
        using var fixture = new GModFixture();

        var error = fixture.Run("local t = {} for i = 1, 50000 do t = {t} end util.TableToJSON(t)").Error;

        Assert.Contains("nested more than 512 levels", error!.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Exponential_output_is_stopped_by_the_limits()
    {
        using var fixture = new GModFixture(limits: new LuaExecutionLimits { MaxInstructions = 100_000 });

        var result = fixture.Run("local t = {1} for i = 1, 60 do t = {t, t} end util.TableToJSON(t)");

        Assert.Equal(LuaExecutionStatus.LimitExceeded, result.Status);
    }

    [Fact]
    public void Argument_must_be_a_table()
    {
        using var fixture = new GModFixture();

        Assert.Contains(
            "bad argument #1 to 'TableToJSON' (table expected, got string)",
            fixture.Run("util.TableToJSON('x')").Error!.Message,
            StringComparison.Ordinal);
    }
}
