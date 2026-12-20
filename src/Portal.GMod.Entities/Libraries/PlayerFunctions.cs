using Portal.GMod.Entities.Management;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides <c>Player</c> and the part of the <c>player</c> library that lists players.</summary>
internal sealed class PlayerFunctions(EntityTypes types, PlayerManager players, ScriptRealm realm) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("Player", arguments =>
        {
            var userId = arguments.GetNumber(0);
            return [types.ToValue(players.All.FirstOrDefault(player => player.UserId == userId))];
        });
        context.Register("player.GetByID", arguments =>
        {
            // Connections are numbered from 0, and players from 1.
            var index = arguments.GetNumber(0) + 1;
            return [types.ToValue(players.All.FirstOrDefault(player => player.Index == index))];
        });

        context.Register("player.GetAll", _ => [types.ToList(players.All)]);
        context.Register("player.GetHumans", _ => [types.ToList(players.All.Where(player => !player.Profile.IsBot))]);
        context.Register("player.GetBots", _ => [types.ToList(players.All.Where(player => player.Profile.IsBot))]);
        context.Register("player.GetCount", _ => [ScriptValue.FromNumber(players.All.Count)]);

        if (realm == ScriptRealm.Server)
        {
            context.Register("player.CreateNextBot", arguments =>
                [types.ToValue(players.ConnectBot(LuaText.Decode(arguments.GetString(0))))]);
        }
        else
        {
            context.Register("LocalPlayer", _ => [types.ToValue(players.Local)]);
        }
    }
}
