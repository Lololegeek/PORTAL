using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods that do something to a player, and <c>PrintMessage</c>.</summary>
internal sealed class PlayerActionMethods(EntityTypes types, PlayerManager players, IWorld world) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        AddAction("Kill", player => players.Kill(player, isSilent: false));
        AddAction("KillSilent", player => players.Kill(player, isSilent: true));
        AddAction("Kick", players.Disconnect);

        types.AddPlayerMethod("ChatPrint", (player, arguments) =>
        {
            Show(context, player, MessageDestination.Talk, arguments.GetString(1));
            return [];
        });
        types.AddPlayerMethod("PrintMessage", (player, arguments) =>
        {
            Show(context, player, GetDestination(arguments, 1), arguments.GetString(2));
            return [];
        });
        context.Register("PrintMessage", arguments =>
        {
            var destination = GetDestination(arguments, 0);
            var message = arguments.GetString(1);
            foreach (var player in players.All)
            {
                Show(context, player, destination, message);
            }

            return [];
        });
    }

    private static MessageDestination GetDestination(HostCallArguments arguments, int index)
    {
        var destination = (MessageDestination)EngineInteger.From(arguments.GetNumber(index));
        return Enum.IsDefined(destination) ? destination : throw arguments.BadArgument(index, "HUD_PRINT constant");
    }

    private void AddAction(string name, Action<GamePlayer> action) => types.AddServerPlayerMethod(name, (player, _) =>
    {
        action(player);
        return [];
    });

    private void Show(ILuaExecutionContext context, GamePlayer player, MessageDestination destination, string message)
    {
        var text = LuaText.Decode(message).TrimEnd('\n');
        if (!world.TryShowMessage(player.Body, destination, text))
        {
            context.WriteLine($"[to {player.Profile.Name}] {text}");
        }
    }
}
