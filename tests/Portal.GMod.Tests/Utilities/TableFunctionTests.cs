namespace Portal.GMod.Tests.Utilities;

public sealed class TableFunctionTests
{
    /// <summary>Writes tables in a short form with sorted keys, such as <c>{1=a x=2}</c>.</summary>
    private const string Helpers =
        """
        local function show(value)
            if !istable(value) then return tostring(value) end
            local parts = {}
            for key, item in SortedPairs(value) do parts[#parts + 1] = key .. "=" .. show(item) end
            return "{" .. table.concat(parts, " ") .. "}"
        end
        local function list(...)
            local parts = { ... }
            for i = 1, select("#", ...) do parts[i] = show(parts[i]) end
            return table.concat(parts, " ")
        end

        """;

    [Theory]
    [InlineData("table.Count({ 1, 2, x = 3 })", "3")]
    [InlineData("table.IsEmpty({}), table.IsEmpty({ false })", "true false")]
    [InlineData("table.insert({ 'a' }, 'b'), table.insert({ 'a', 'b' }, 1, 'c')", "2 1")]
    [InlineData("table.HasValue({ 'a', 'b' }, 'b'), table.HasValue({}, 'b')", "true false")]
    [InlineData("table.KeyFromValue({ x = 'a' }, 'a'), table.KeysFromValue({ 'a', 'b', 'a' }, 'a')", "x {1=1 2=3}")]
    [InlineData("table.GetKeys({ x = 1 }), table.GetWinningKey({ a = 1, b = 5, c = 3 })", "{1=x} b")]
    [InlineData("table.GetFirstKey({ 5 }), table.GetFirstValue({ 5 })", "1 5")]
    [InlineData("table.GetLastKey({ 5, 6 }), table.GetLastValue({ 5, 6 })", "2 6")]
    [InlineData("table.Merge({ a = 1, n = { x = 1 } }, { b = 2, n = { y = 2 } })", "{a=1 b=2 n={x=1 y=2}}")]
    [InlineData("table.Add({ 1 }, { 2, 3 })", "{1=1 2=2 3=3}")]
    [InlineData("table.Reverse({ 1, 2, 3 }), table.Flip({ a = 'b' })", "{1=3 2=2 3=1} {b=a}")]
    [InlineData("table.IsSequential({ 1, 2 }), table.IsSequential({ x = 1 })", "true false")]
    [InlineData("table.ClearKeys({ x = 5 }), table.ClearKeys({ x = { y = 1 } }, true)", "{1=5} {1={__key=x y=1}}")]
    [InlineData("table.SortByKey({ a = 1, b = 3, c = 2 }), table.SortByKey({ a = 1, b = 3 }, true)", "{1=b 2=c 3=a} {1=a 2=b}")]
    [InlineData("table.MemberValuesFromKey({ { v = 1 }, { v = 2 } }, 'v')", "{1=1 2=2}")]
    [InlineData("table.LowerKeyNames({ AB = 1 })", "{ab=1}")]
    [InlineData("table.CollapseKeyValue({ { Key = 'a', Value = 1 } })", "{a=1}")]
    [InlineData("table.FindNext({ 1, 2, 3 }, 3), table.FindPrev({ 1, 2, 3 }, 1)", "1 3")]
    [InlineData("table.maxn({ [3] = 1, [10] = 1 }), table.getn({ 1, 2 })", "10 2")]
    [InlineData("select(2, table.Pack(1, nil, 3)), table.move({ 1, 2, 3 }, 1, 2, 2)", "3 {1=1 2=1 3=2}")]
    [InlineData("table.ToString({ 1, a = 'b' }, 'T', false)", "T={[1]=1,a=\"b\",}")]
    [InlineData("table.DeSanitise(table.Sanitise({ v = Vector(1, 2, 3), n = 1 }))", "{n=1 v=1.000000 2.000000 3.000000}")]
    [InlineData("table.Inherit({ a = 1 }, { a = 2, b = 3 }).b, table.Inherit({}, { b = 3 }).BaseClass", "3 {b=3}")]
    [InlineData("table.HasValue({ 4, 5 }, table.Random({ 4, 5 }))", "true")]
    public void Expression_matches_gmod(string expression, string expected) =>
        Assert.Equal([expected], GModFixture.Output($"{Helpers}Msg(list({expression}))"));

    [Theory]
    [InlineData("table.Empty(t)", "{}")]
    [InlineData("table.ForceInsert(t, 9)", "{1=3 2=1 3=2 4=9}")]
    [InlineData("table.RemoveByValue(t, 1)", "{1=3 2=2}")]
    [InlineData("table.SortDesc(t)", "{1=3 2=2 3=1}")]
    [InlineData("table.CopyFromTo({ 7 }, t)", "{1=7}")]
    [InlineData("table.Shuffle(t) table.sort(t)", "{1=1 2=2 3=3}")]
    [InlineData("table.ForEach(t, function(k, v) t[k] = v * 2 end)", "{1=6 2=2 3=4}")]
    [InlineData("table.foreach(t, function(k, v) t[k] = v * 2 end)", "{1=6 2=2 3=4}")]
    [InlineData("table.foreachi(t, function(k, v) t[k] = v * 2 end)", "{1=6 2=2 3=4}")]
    [InlineData("t = { { v = 1 }, { v = 2 } } table.SortByMember(t, 'v')", "{1={v=2} 2={v=1}}")]
    [InlineData("t = { { v = 2 }, { v = 1 } } table.SortByMember(t, 'v', true)", "{1={v=1} 2={v=2}}")]
    public void Statement_changes_the_table_in_place(string statement, string expected) =>
        Assert.Equal([expected], GModFixture.Output($"{Helpers}local t = {{ 3, 1, 2 }} {statement} print(show(t))"));

    [Fact]
    public void Copy_is_deep_and_keeps_cycles() =>
        Assert.Equal(["true true true"], GModFixture.Output(
            Helpers +
            """
            local t = { n = { 1 }, v = Vector(1, 2, 3) }
            t.self = t
            local c = table.Copy(t)
            print(list(c.self == c, c.n != t.n, c.v == t.v))
            """));
}
