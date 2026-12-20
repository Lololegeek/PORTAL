using System.Globalization;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods that tell who a player is.</summary>
internal sealed class PlayerIdentityMethods(EntityTypes types, IWorld world, TimerScheduler scheduler) : ILuaLibrary
{
    /// <summary>The 64-bit identifier of the first bot.</summary>
    private const ulong FirstBotCommunityId = 90071996842377216;

    public void Install(ILuaExecutionContext context)
    {
        AddText("Nick", player => player.Profile.Name);
        AddText("SteamID", player => player.Profile.IsBot ? "BOT" : player.Profile.SteamId.ToString());
        AddText("SteamID64", player => GetCommunityId(player.Profile).ToString(CultureInfo.InvariantCulture));
        AddNumber("AccountID", player => player.Profile.SteamId.AccountId);
        AddNumber("UniqueID", player => LegacyUniqueId.Compute(player, world));
        AddNumber("UserID", player => player.UserId);
        types.AddPlayerMethod("IsBot", (player, _) => [ScriptValue.FromBoolean(player.Profile.IsBot)]);

        types.AddPlayerMethod("IsListenServerHost", (player, _) =>
            [ScriptValue.FromBoolean(!world.IsDedicated && player.Index == 1)]);
        types.AddServerPlayerMethod("IsFullyAuthenticated", (player, _) =>
            [ScriptValue.FromBoolean(!player.Profile.IsBot)]);
        types.AddServerPlayerMethod("IsConnected", (_, _) => [ScriptValue.FromBoolean(true)]);
        types.AddServerPlayerMethod("IPAddress", (player, _) =>
            [ScriptValue.FromText(player.Profile.IsBot ? "Error!" : player.Profile.Address)]);
        types.AddServerPlayerMethod("TimeConnected", (player, _) =>
        {
            var time = player.Profile.IsBot ? TimeSpan.Zero : scheduler.CurrentTime - player.CreationTime;
            return [ScriptValue.FromNumber(time.TotalSeconds)];
        });
    }

    private static ulong GetCommunityId(PlayerProfile profile) =>
        profile.IsBot ? FirstBotCommunityId + profile.SteamId.AccountId : profile.SteamId.CommunityId;

    private void AddText(string name, Func<GamePlayer, string> get) =>
        types.AddPlayerMethod(name, (player, _) => [ScriptValue.FromText(get(player))]);

    private void AddNumber(string name, Func<GamePlayer, double> get) =>
        types.AddPlayerMethod(name, (player, _) => [ScriptValue.FromNumber(get(player))]);
}
