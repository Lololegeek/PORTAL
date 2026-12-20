namespace Portal.GMod.Tests.Utilities;

public sealed class ListFunctionTests
{
    [Fact]
    public void Lists_hold_values_and_keys()
    {
        var output = GModFixture.Output(
            """
            print(list.Contains("a", 1), list.HasEntry("a", "k"), list.GetForEdit("a", true))
            print(list.Add("a", "x"), list.Add("a", "y"), list.Contains("a", "y"), table.concat(list.Get("a")))
            list.Set("b", "k", { value = 1 })
            list.Get("b").k.value = 2
            list.GetEntry("b", "k").value = 3
            print(list.GetEntry("b", "k").value, list.HasEntry("b", "k"), list.GetEntry("b", "x"))
            list.GetForEdit("b").k.value = 4
            print(list.Get("b").k.value, table.HasValue(list.GetTable(), "b"))
            list.RemoveEntry("b", "k")
            print(list.HasEntry("b", "k"))
            """);

        Assert.Equal(["false\tfalse\tnil", "1\t2\ttrue\txy", "1\ttrue\tnil", "4\ttrue", "false"], output);
    }

    [Theory]
    [InlineData("util.StringToType('5 6 7', 'Vector')", "5.000000 6.000000 7.000000")]
    [InlineData("util.StringToType('5 6 7', 'angle')", "5.000 6.000 7.000")]
    [InlineData("util.StringToType('5.6', 'float'), util.StringToType('5.6', 'INT')", "5.6 6")]
    [InlineData("util.StringToType('0', 'bool'), util.StringToType('x', 'string')", "false x")]
    public void Converts_strings(string expression, string expected)
    {
        Assert.Equal(expected, GModFixture.Evaluate(expression));
    }

    [Fact]
    public void Unknown_type_is_printed()
    {
        Assert.Equal(
            ["util.StringToType: unknown type \"x\"!", "nil"],
            GModFixture.Output("local value = util.StringToType('1', 'x') print(value)"));
    }
}
