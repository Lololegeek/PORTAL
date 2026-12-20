namespace Portal.GMod.Tests.Api;

public sealed class IsValidTests
{
    [Theory]
    [InlineData("nil", "false")]
    [InlineData("false", "false")]
    [InlineData("{}", "false")]
    [InlineData("'text'", "false")]
    [InlineData("{ IsValid = function() return true end }", "true")]
    [InlineData("{ IsValid = function() return false end }", "false")]
    [InlineData("{ IsValid = function() end }", "false")]
    [InlineData("setmetatable({}, { __index = { IsValid = function() return true end } })", "true")]
    public void Follows_the_gmod_convention(string value, string expected)
    {
        Assert.Equal([expected], GModFixture.Output($"print(IsValid({value}))"));
    }

    [Fact]
    public void Number_is_an_error()
    {
        Assert.Equal(["false"], GModFixture.Output("print((pcall(IsValid, 1)))"));
    }
}
