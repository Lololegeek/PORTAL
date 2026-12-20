using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Json;

public sealed class JsonToTableTests
{
    private static string Read(string json, string expressions) =>
        GModFixture.Output($"local t = util.JSONToTable([==[{json}]==]) print({expressions})").Single().Replace('\t', ' ');

    [Theory]
    [InlineData("""{"a":1,"b":true,"c":"x","d":{"e":[1,2]}}""", "t.a, t.b, t.c, t.d.e[2]", "1 true x 2")]
    [InlineData("[1,null,3]", "t[1], t[2], t[3]", "1 nil 3")]
    [InlineData("""{"a":null}""", "t.a, next(t)", "nil nil")]
    [InlineData("[]", "#t, next(t)", "0 nil")]
    [InlineData("""{"a":1,"a":2}""", "t.a", "2")]
    [InlineData("""["\"\\\/\b\f\n\r\t"]""", "t[1] == '\"\\\\/\\b\\f\\n\\r\\t'", "true")]
    [InlineData("""["\u00e9\ud83d\ude00"]""", "t[1]", "é😀")]
    public void Values_are_converted(string json, string expressions, string expected) =>
        Assert.Equal(expected, Read(json, expressions));

    [Theory]
    [InlineData("""{"12":1}""", "t[12], t['12']", "1 nil")]
    [InlineData("""{"-1.5":1}""", "t[-1.5]", "1")]
    [InlineData("""{"true":1}""", "t[true], t['true']", "1 nil")]
    [InlineData("""{"iNF":1}""", "t[math.huge]", "1")]
    [InlineData("""{"12a":1," 12":2,"0x10":3}""", "t['12a'], t[' 12'], t['0x10']", "1 2 3")]
    public void Keys_that_look_like_other_types_are_converted(string json, string expressions, string expected) =>
        Assert.Equal(expected, Read(json, expressions));

    [Fact]
    public void Conversions_of_keys_can_be_disabled() => Assert.Equal(
        "1 nil",
        GModFixture.Evaluate(
            """
            (function()
                local t = util.JSONToTable('{"76561198000000000":1}', false, true)
                return t['76561198000000000'], t[76561198000000000]
            end)()
            """.ReplaceLineEndings(" ")));

    [Theory]
    [InlineData("""{"p":"[1 2.5 -3]"}""", "type(t.p), t.p == Vector(1, 2.5, -3)", "Vector true")]
    [InlineData("""{"p":"{0 90 0}"}""", "type(t.p), t.p == Angle(0, 90, 0)", "Angle true")]
    [InlineData("""{"p":"[1 2]"}""", "type(t.p)", "string")]
    [InlineData("""{"p":"[a b c]"}""", "type(t.p)", "string")]
    public void Bracketed_numbers_become_vectors_and_angles(string json, string expressions, string expected) =>
        Assert.Equal(expected, Read(json, expressions));

    [Theory]
    [InlineData("[1, 2, /* two */ 3, // three\n]")]
    [InlineData("\uFEFF[1, 2, 3]")]
    public void Comments_trailing_commas_and_byte_order_marks_are_accepted(string json) =>
        Assert.Equal("3", Read(json, "#t"));

    [Theory]
    [InlineData("")]
    [InlineData("14525")]
    [InlineData("true")]
    [InlineData("waffle")]
    [InlineData("{")]
    [InlineData("[1] [2]")]
    [InlineData("{'a':1}")]
    [InlineData("[\"a\nb\"]")]
    [InlineData("""["\ud83d"]""")]
    [InlineData("[1e999]")]
    public void Invalid_json_gives_nil(string json) => Assert.Equal("nil", Read(json, "t"));

    [Fact]
    public void Strings_that_are_not_utf8_keep_their_bytes() => Assert.Equal(
        "true true",
        GModFixture.Evaluate("""
            util.JSONToTable('["\233"]')[1] == '\233', util.JSONToTable('["\233\\n"]')[1] == '\233\n'
            """.Trim()));

    [Theory]
    [InlineData("", "15000")]
    [InlineData(", true", "20000")]
    public void Only_15000_keys_are_read_unless_limits_are_ignored(string options, string expected) => Assert.Equal(
        [expected],
        GModFixture.Output(
            $"print(#util.JSONToTable('[' .. string.rep('1', 20000, ',') .. ']'{options}))"));

    [Fact]
    public void Deep_nesting_gives_nil_instead_of_a_crash() => Assert.Equal(
        "nil nil",
        GModFixture.Evaluate(
            "util.JSONToTable(string.rep('[', 50000)), "
            + "util.JSONToTable(string.rep('[', 50000) .. string.rep(']', 50000), true)"));

    [Fact]
    public void Nan_key_is_an_error()
    {
        using var fixture = new GModFixture();

        Assert.Contains(
            "table index is NaN",
            fixture.Run("""util.JSONToTable('{"nan":123}')""").Error!.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Table_survives_a_round_trip() => Assert.Equal(
        ["1000.000000 20.000000 3.000000\t0.000 90.000 0.000\tDave - Store Owner\t255\tfalse"],
        GModFixture.Output(
            """
            local t = util.JSONToTable(util.TableToJSON({
                pos = Vector(1000, 20, 3),
                rot = Angle(0, 90, 0),
                col = Color(255, 0, 0, 20),
                text = "Dave - Store Owner",
            }))
            print(t.pos, t.rot, t.text, t.col.r, IsColor(t.col))
            """));
}
