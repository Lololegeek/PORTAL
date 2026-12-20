using Portal.GMod.API;
using Portal.GMod.Entities.Model;
using Portal.GMod.Networking;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Tests.Networking;

/// <summary>A server with two players, Al and Bo, and the client of Al.</summary>
internal sealed class NetworkFixture : IDisposable
{
    public NetworkFixture()
    {
        var strings = new NetworkStringTable();
        Server = new GModFixture(new GModEnvironmentOptions
        {
            AllowSimulation = true,
            NetworkStrings = strings,
            NetworkTransport = ServerTransport,
        });
        Client = new GModFixture(new GModEnvironmentOptions
        {
            Realm = ScriptRealm.Client,
            NetworkStrings = strings,
            NetworkTransport = ClientTransport,
        });
        Al = Connect("Al", 1);
        Connect("Bo", 2);
        Client.Runtime.Execute(() =>
            Client.Environment.Players.Local = Client.Environment.Players.AddCopy(Al.Index, Al.UserId, Al.Profile));
    }

    public GModFixture Server { get; }

    public GModFixture Client { get; }

    public RecordingTransport ServerTransport { get; } = new();

    public RecordingTransport ClientTransport { get; } = new();

    public GamePlayer Al { get; }

    /// <summary>Writes a message named <c>test</c> on the server, and reads it on the client of Al.</summary>
    /// <returns>The output of the client.</returns>
    public IReadOnlyList<string> Transfer(string write, string read)
    {
        Server.Run($"util.AddNetworkString('test') net.Start('test') {write} net.Send(Player(1))").ThrowIfFailed();
        Client.Run($"net.Receive('test', function(len) {read} end)").ThrowIfFailed();
        return DeliverToClient().Output;
    }

    /// <summary>Delivers the last message of the server to the client of Al.</summary>
    public LuaExecutionResult DeliverToClient()
    {
        var message = ServerTransport.Sent[^1].Message;
        var result = Client.Runtime.Execute(() => Client.Environment.Network.Receive(message)).ThrowIfFailed();
        Assert.Empty(result.NonFatalErrors);
        return result;
    }

    public void Dispose()
    {
        Server.Dispose();
        Client.Dispose();
    }

    private GamePlayer Connect(string name, uint account)
    {
        GamePlayer? player = null;
        Server.Runtime.Execute(() =>
            player = Server.Environment.Players.Connect(new PlayerProfile(name, new SteamId(account)))).ThrowIfFailed();
        return player!;
    }
}
