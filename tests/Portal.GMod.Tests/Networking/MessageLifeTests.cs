using Portal.GMod.Networking;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Networking;

public sealed class MessageLifeTests
{
    [Fact]
    public void Messages_reach_the_chosen_players()
    {
        using var fixture = new NetworkFixture();

        fixture.Server.Run(
            """
            util.AddNetworkString("a")
            player.CreateNextBot("bot")
            local function send(name, ...) net.Start("a") net[name](...) end
            local al, bo = Player(1), Player(2)
            send("Send", al)
            send("Send", { bo, al, bo, NULL, "x" })
            send("SendOmit", al)
            send("SendOmit", { al, bo })
            send("Broadcast")
            """).ThrowIfFailed();

        Assert.Equal(
            ["Al", "Al", "Bo", "Bo", "Al", "Bo"],
            fixture.ServerTransport.Sent.Select(sent => sent.Player?.Profile.Name));
    }

    [Fact]
    public void Server_receives_the_sender_and_the_length()
    {
        using var fixture = new NetworkFixture();
        fixture.Server.Run(
            """
            util.AddNetworkString("Buy")
            net.Receive("BUY", function(len, ply) print(len, ply, net.ReadString()) end)
            """).ThrowIfFailed();
        fixture.Client.Run("net.Start('buy') net.WriteString('gun') net.SendToServer()").ThrowIfFailed();

        var message = Assert.Single(fixture.ClientTransport.Sent).Message;
        var result = fixture.Server.Runtime.Execute(
            () => fixture.Server.Environment.Network.Receive(message, fixture.Al));

        Assert.Equal(["32\tPlayer [1][Al]\tgun"], result.ThrowIfFailed().Output);
    }

    [Fact]
    public void Messages_can_be_measured_cancelled_and_replaced()
    {
        using var fixture = new NetworkFixture();

        var output = fixture.Server.Run(
            """
            util.AddNetworkString("a") util.AddNetworkString("b")
            print((net.BytesWritten()), (net.BytesLeft()))
            print(net.Start("a"), net.BytesWritten())
            net.WriteBit(true)
            print(net.BytesWritten())
            net.Abort()
            print((net.BytesWritten()), pcall(net.Broadcast))
            net.Start("a") net.WriteString("lost")
            net.Start("b", true) net.Send(Player(1))
            """).ThrowIfFailed().Output;

        Assert.Equal(
            ["nil\tnil", "true\t3\t24", "4\t25", "nil\tfalse\ttest.lua:7: net.Broadcast was called without net.Start"],
            output.Select(line => line.Replace("[C]: ", string.Empty, StringComparison.Ordinal)));
        var message = Assert.Single(fixture.ServerTransport.Sent).Message;
        Assert.Equal([2, 0], message.Data.ToArray());
        Assert.False(message.IsReliable);
    }

    [Fact]
    public void Receiver_can_answer_while_reading()
    {
        using var fixture = new NetworkFixture();

        var output = fixture.Transfer(
            "net.WriteString('first') net.WriteString('second')",
            """
            local first = net.ReadString()
            net.Start("test") net.WriteString(first) net.SendToServer()
            print(len, first, net.ReadString())
            """);

        Assert.Equal(["104\tfirst\tsecond"], output);
        Assert.Single(fixture.ClientTransport.Sent);
    }

    [Fact]
    public void Failing_receiver_is_reported_and_ends_the_message()
    {
        using var fixture = new NetworkFixture();
        fixture.Server.Run("util.AddNetworkString('a') net.Start('a') net.WriteBit(true) net.Broadcast()").ThrowIfFailed();
        fixture.Client.Run("net.Receive('a', function() error('x') end)").ThrowIfFailed();
        var message = fixture.ServerTransport.Sent[0].Message;

        var result = fixture.Client.Runtime.Execute(() => fixture.Client.Environment.Network.Receive(message));

        Assert.Contains("x", Assert.Single(result.NonFatalErrors).Message, StringComparison.Ordinal);
        Assert.Equal(["nil"], fixture.Client.Run("print((net.BytesLeft()))").Output);
    }

    [Fact]
    public void Message_without_receiver_is_ignored()
    {
        using var fixture = new NetworkFixture();
        fixture.Server.Run("util.AddNetworkString('a') net.Start('a') net.Broadcast()").ThrowIfFailed();

        Assert.Empty(fixture.DeliverToClient().Output);
    }

    [Theory]
    [InlineData("net.Start('unknown')", "unpooled message name 'unknown'")]
    [InlineData("net.WriteBit(true)", "net.WriteBit was called without net.Start")]
    [InlineData("util.AddNetworkString('a') net.Start('a') net.Send(nil)", "Player, CRecipientFilter or table")]
    [InlineData("util.AddNetworkString('a') net.Start('a') net.Send(ents.Create('prop'))", "Player, CRecipientFilter or table")]
    public void Misuse_is_an_error(string source, string message)
    {
        using var fixture = new GModFixture();

        Assert.Contains(message, fixture.Run(source).Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Size_is_limited()
    {
        using var fixture = new NetworkFixture();

        var result = fixture.Server.Run(
            """
            util.AddNetworkString("a")
            net.Start("a") net.WriteString(string.rep("x", 65532)) net.Send(Player(1))
            net.Start("a") net.WriteString(string.rep("x", 65533)) net.WriteBit(true) net.Send(Player(1))
            """);

        Assert.Contains("'a' is larger than 65533 bytes", result.Error?.Message, StringComparison.Ordinal);
        Assert.Equal((65_533 * 8) + 16, Assert.Single(fixture.ServerTransport.Sent).Message.BitCount);
    }

    [Fact]
    public void Names_are_numbered()
    {
        var output = GModFixture.Output(
            """
            print(util.NetworkStringToID("a"), util.AddNetworkString("a"), util.AddNetworkString("b"), util.AddNetworkString("A"))
            print(util.NetworkStringToID("b"), util.NetworkIDToString(2), util.NetworkIDToString(3), util.NetworkIDToString(0))
            for i = 3, 4095 do util.AddNetworkString("name" .. i) end
            print(util.AddNetworkString("last"), util.AddNetworkString("b"))
            """);

        Assert.Equal(
            ["0\t1\t2\t1", "2\tb\tnil\tnil", "Warning:  Table networkstring is full, can't add last", "0\t2"],
            output);
    }

    [Fact]
    public void Each_side_only_has_its_own_functions()
    {
        using var fixture = new NetworkFixture();
        const string Source = "print(net.Broadcast != nil, util.AddNetworkString != nil, net.SendToServer != nil, LocalPlayer != nil)";

        Assert.Equal(["true\ttrue\tfalse\tfalse"], fixture.Server.Run(Source).Output);
        Assert.Equal(["false\tfalse\ttrue\ttrue"], fixture.Client.Run(Source).Output);
    }

    [Fact]
    public void Server_reset_forgets_the_names()
    {
        var strings = new NetworkStringTable();
        using var fixture = new GModFixture(new() { NetworkStrings = strings });
        fixture.Run("util.AddNetworkString('a')").ThrowIfFailed();
        Assert.True(strings.TryGetId("a", out _));

        fixture.Runtime.Reset();

        Assert.False(strings.TryGetId("a", out _));
    }

    [Fact]
    public void Copied_player_can_leave()
    {
        using var fixture = new NetworkFixture();
        var players = fixture.Client.Environment.Players;

        fixture.Client.Runtime.Execute(() => players.RemoveCopy(players.Local!)).ThrowIfFailed();

        Assert.Equal(["false\t0"], fixture.Client.Run("print(IsValid(LocalPlayer()), player.GetCount())").Output);
    }
}
