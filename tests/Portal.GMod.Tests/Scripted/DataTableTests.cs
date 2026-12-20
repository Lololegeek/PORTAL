namespace Portal.GMod.Tests.Scripted;

public sealed class DataTableTests
{
    /// <summary>Registers the class <c>a</c> and creates the entity <c>a</c>.</summary>
    private static string Create(string setup) =>
        $$"""
        scripted_ents.Register({ Type = "anim", SetupDataTables = function(self) {{setup}} end }, "a")
        local a = ents.Create("a")

        """;

    [Fact]
    public void Variables_have_accessors_and_defaults()
    {
        var output = GModFixture.Output(
            Create("""
                self:NetworkVar("Int", 0, "Amount") self:NetworkVar("Int", "Price") self:NetworkVar("String", 1, "Title")
                self:NetworkVar("Entity", 0, "Target") self:NetworkVar("Bool", 0, "Active") self:NetworkVar("Vector", 0, "Spot")
                """) +
            """
            print(a:GetAmount(), a:GetPrice(), a:GetTitle() == "", a:GetTarget(), a:GetActive(), a:GetSpot())
            a:SetAmount(5.9) a:SetPrice(7) a:SetTitle("x") a:SetTarget(a) a:SetActive(true) a:SetSpot(Vector(1, 2, 3))
            print(a:GetAmount(), a:GetPrice(), a:GetTitle(), a:GetTarget() == a, a:GetActive(), a:GetSpot())
            print(a:GetDTInt(0), a:GetDTInt(1), a:GetDTString(1), a.dt.Price, a.dt.Missing)
            a.dt.Price = 8
            print(a:GetPrice(), a:IsDTVarSlotUsed("Int", 1), a:IsDTVarSlotUsed("Int", 2))
            """);

        Assert.Equal(
            [
                "0\t0\ttrue\t[NULL Entity]\tfalse\t0.000000 0.000000 0.000000",
                "5\t7\tx\ttrue\ttrue\t1.000000 2.000000 3.000000",
                "5\t7\tx\t7\tnil",
                "8\ttrue\tfalse",
            ],
            output);
    }

    [Fact]
    public void Entities_do_not_share_their_values()
    {
        var output = GModFixture.Output(
            Create("self:NetworkVar('Int', 0, 'Amount')") +
            """
            local b = ents.Create("a")
            a:SetAmount(1) b:SetAmount(2)
            print(a:GetAmount(), b:GetAmount())
            """);

        Assert.Equal(["1\t2"], output);
    }

    [Fact]
    public void Notifications_receive_the_old_and_new_values()
    {
        var output = GModFixture.Output(
            Create("""
                self:NetworkVar("Int", 0, "Amount")
                self:NetworkVarNotify("Amount", function(ent, name, old, new) print(ent, name, old, new) end)
                """) +
            "a:SetAmount(5) a:SetAmount(5) print(pcall(a.NetworkVarNotify, a, 'x', print))");

        Assert.Equal(["Entity [17][a]\tAmount\t0\t5", "Entity [17][a]\tAmount\t5\t5"], output.Take(2));
        Assert.StartsWith("false\t", output[2], StringComparison.Ordinal);
    }

    [Fact]
    public void Elements_use_a_component_of_a_vector()
    {
        var output = GModFixture.Output(
            Create("self:NetworkVarElement('Vector', 0, 'x', 'Width') self:NetworkVarElement('Vector', 'y', 'Height')") +
            """
            a:SetWidth(5) a:SetHeight(2)
            print(a:GetWidth(), a:GetHeight(), a:GetDTVector(0), a:GetDTVector(1))
            """);

        Assert.Equal(["5\t2\t5.000000 0.000000 0.000000\t0.000000 2.000000 0.000000"], output);
    }

    [Fact]
    public void Values_can_be_saved_and_restored()
    {
        var output = GModFixture.Output(
            Create("self:NetworkVar('Int', 0, 'Amount') self:NetworkVar('Entity', 0, 'Target')") +
            """
            a:SetAmount(5)
            local saved = a:GetNetworkVars()
            print(table.Count(saved), saved.Amount)
            local b = ents.Create("a")
            b:RestoreNetworkVars(saved)
            b:RestoreNetworkVars(nil)
            print(b:GetAmount(), ents.Create("a").missing)
            """);

        Assert.Equal(["1\t5", "5\tnil"], output);
    }

    [Fact]
    public void Key_values_set_variables()
    {
        var output = GModFixture.Output(
            Create("self:NetworkVar('Int', 0, 'Amount', { KeyName = 'Amount', Edit = { type = 'Int' } })") +
            """
            a:SetKeyValue("AMOUNT", "12")
            print(a:GetAmount(), a:GetNetworkKeyValue("amount"), (a:GetNetworkKeyValue("x")))
            a:EditValue("amount", "13")
            print(a:GetAmount(), a:GetEditingData().Amount.title)
            """);

        Assert.Equal(["12\t12\tnil", "13\tAmount"], output);
    }

    [Theory]
    [InlineData("a:NetworkVar('Number', 0, 'X')", "invalid network variable type 'Number'")]
    [InlineData("a:NetworkVar('Int', 32, 'X')", "slot 32 is out of range")]
    [InlineData("a:NetworkVar('Int', 0)", "needs a name")]
    [InlineData("for i = 0, 4 do a:NetworkVar('String', 'X' .. i) end", "every network variable slot of type String")]
    [InlineData("a:SetDTString(4, 'x')", "slot from 0 to 3 expected")]
    [InlineData("a:GetDTInt(-1)", "slot from 0 to 31 expected")]
    public void Misuse_is_an_error(string source, string message)
    {
        using var fixture = new GModFixture();

        Assert.Contains(message, fixture.Run(Create(string.Empty) + source).Error?.Message, StringComparison.Ordinal);
    }
}
