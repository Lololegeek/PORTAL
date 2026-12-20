using System.Globalization;
using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods about the ammunition of a player. Types are named, as numbers would need the list of the
/// game: a type given as a number is not the same as its name.
/// </summary>
internal sealed class PlayerAmmoMethods(EntityTypes types) : ILuaLibrary
{
    /// <summary>Source sends ammunition counts on 16 bits.</summary>
    private const int MaxAmmo = 9999;

    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("GetAmmoCount", (player, arguments) =>
            [ScriptValue.FromNumber(player.Inventory.Ammo.GetValueOrDefault(GetType(arguments, 1)))]);
        types.AddServerPlayerMethod("GiveAmmo", (player, arguments) =>
        {
            var type = GetType(arguments, 2);
            var before = player.Inventory.Ammo.GetValueOrDefault(type);
            Set(player, type, before + EngineInteger.From(arguments.GetNumber(1)));
            return [ScriptValue.FromNumber(player.Inventory.Ammo[type] - before)];
        });
        types.AddServerPlayerMethod("SetAmmo", (player, arguments) =>
        {
            Set(player, GetType(arguments, 2), EngineInteger.From(arguments.GetNumber(1)));
            return [];
        });
        types.AddServerPlayerMethod("RemoveAmmo", (player, arguments) =>
        {
            var type = GetType(arguments, 2);
            Set(player, type, player.Inventory.Ammo.GetValueOrDefault(type) - EngineInteger.From(arguments.GetNumber(1)));
            return [];
        });
        foreach (var name in (string[])["StripAmmo", "RemoveAllAmmo"])
        {
            types.AddServerPlayerMethod(name, (player, _) =>
            {
                player.Inventory.Ammo.Clear();
                return [];
            });
        }
    }

    private static string GetType(HostCallArguments arguments, int index) =>
        arguments[index].TryGetNumber(out var number)
            ? number.ToString(CultureInfo.InvariantCulture)
            : LuaText.Decode(arguments.GetString(index)).ToLowerInvariant();

    private static void Set(GamePlayer player, string type, int count) =>
        player.Inventory.Ammo[type] = Math.Clamp(count, 0, MaxAmmo);
}
