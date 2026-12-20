namespace Portal.GMod.Tests.Utilities;

public sealed class TableIteratorTests
{
    [Theory]
    [InlineData("SortedPairs({ c = 1, a = 2, b = 3 })", "a2 b3 c1")]
    [InlineData("SortedPairs({ c = 1, a = 2, b = 3 }, true)", "c1 b3 a2")]
    [InlineData("SortedPairsByValue({ c = 1, a = 3, b = 2 })", "c1 b2 a3")]
    [InlineData("SortedPairsByValue({ c = 1, a = 3, b = 2 }, true)", "a3 b2 c1")]
    public void Pairs_are_sorted(string iterator, string expected) =>
        Assert.Equal([expected], GModFixture.Output(
            $"local parts = {{}} for k, v in {iterator} do parts[#parts + 1] = k .. v end print(table.concat(parts, ' '))"));

    [Fact]
    public void Pairs_are_sorted_by_member() =>
        Assert.Equal(["b", "a"], GModFixture.Output(
            "for k in SortedPairsByMemberValue({ a = { v = 2 }, b = { v = 1 } }, 'v') do print(k) end"));

    [Fact]
    public void Random_pairs_visit_every_entry() =>
        Assert.Equal(["6"], GModFixture.Output("local n = 0 for _, v in RandomPairs({ 1, 2, 3 }) do n = n + v end print(n)"));
}
