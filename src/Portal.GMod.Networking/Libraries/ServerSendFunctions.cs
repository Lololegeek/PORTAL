using Portal.GMod.Entities;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Networking.Messages;
using Portal.GMod.Networking.Transport;
using Portal.GMod.Networking.UserMessages;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Networking.Libraries;

/// <summary>Provides the functions that send the current message to players.</summary>
internal sealed class ServerSendFunctions(
    MessageState state,
    INetworkTransport transport,
    PlayerManager players) : ILuaLibrary
{
    private const int InstructionsPerRecipient = 20;

    public void Install(ILuaExecutionContext context)
    {
        Register("Send", GetPlayers);
        Register("Broadcast", _ => players.All);
        Register("SendOmit", arguments => players.All.Except(GetPlayers(arguments)));

        void Register(string name, Func<HostCallArguments, IEnumerable<GamePlayer>> getRecipients) =>
            context.Register($"net.{name}", arguments =>
            {
                var recipients = getRecipients(arguments).Where(player => !player.Profile.IsBot).ToArray();
                var message = state.Finish(name);
                context.Charge(InstructionsPerRecipient * recipients.Length);
                foreach (var player in recipients)
                {
                    transport.SendToClient(player, message);
                }

                return [];
            });
    }

    /// <summary>
    /// Gets a player, the players of a <c>CRecipientFilter</c>, or the players of a table. Other values in the table are
    /// ignored.
    /// </summary>
    private static IEnumerable<GamePlayer> GetPlayers(HostCallArguments arguments)
    {
        if (EntityLibrary.FindPlayer(arguments[0]) is { } player)
        {
            return [player];
        }

        if (RecipientFilterType.Find(arguments[0]) is { } filter)
        {
            return filter.Players.ToArray();
        }

        return arguments[0].TryGetTable(out var table)
            ? table.Entries
                .Select(entry => EntityLibrary.FindPlayer(entry.Value))
                .OfType<GamePlayer>()
                .Distinct()
                .OrderBy(recipient => recipient.Index)
            : throw arguments.BadArgument(0, "Player, CRecipientFilter or table");
    }
}
