using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods that give and take weapons. Weapons are entities that follow their owner. Picking up,
/// dropping and firing need a game engine.
/// </summary>
internal sealed class PlayerWeaponMethods(
    EntityTypes types,
    EntityManager entities,
    ScriptedEntities scripts,
    EngineEvents events) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("GetWeapons", (player, _) => [types.ToList(player.Inventory.Weapons)]);
        types.AddPlayerMethod("GetActiveWeapon", (player, _) => [types.ToValue(player.Inventory.ActiveWeapon)]);
        types.AddPlayerMethod("HasWeapon", (player, arguments) =>
            [ScriptValue.FromBoolean(player.Inventory.Find(GetClass(arguments)) is not null)]);
        types.AddPlayerMethod("GetWeapon", (player, arguments) =>
            [types.ToValue(player.Inventory.Find(GetClass(arguments)))]);

        types.AddServerPlayerMethod("Give", (player, arguments) => [types.ToValue(Give(player, GetClass(arguments)))]);
        types.AddServerPlayerMethod("SelectWeapon", (player, arguments) =>
        {
            if (player.Inventory.Find(GetClass(arguments)) is { } weapon)
            {
                Select(player, weapon);
            }

            return [];
        });
        types.AddServerPlayerMethod("StripWeapon", (player, arguments) =>
        {
            if (player.Inventory.Find(GetClass(arguments)) is { } weapon)
            {
                Strip(player, weapon);
            }

            return [];
        });
        types.AddServerPlayerMethod("StripWeapons", (player, _) =>
        {
            foreach (var weapon in player.Inventory.Weapons.ToArray())
            {
                Strip(player, weapon);
            }

            return [];
        });
    }

    private static string GetClass(HostCallArguments arguments) => LuaText.Decode(arguments.GetString(1));

    /// <summary>A player has one weapon of each class. The first one goes to the hands.</summary>
    private GameEntity? Give(GamePlayer player, string className)
    {
        if (!player.IsAlive || player.Inventory.Find(className) is not null || entities.Create(className) is not { } weapon)
        {
            return null;
        }

        weapon.Owner = player;
        weapon.MoveTo(player.WorldTransform);
        weapon.TrySetParent(player);
        weapon.Body.Spawn();
        scripts.OnSpawned(weapon);
        player.Inventory.Add(weapon);
        scripts.Call(weapon, "Equip", player.Value);
        events.Fire("WeaponEquip", weapon.Value, player.Value);
        if (player.Inventory.ActiveWeapon is null)
        {
            Select(player, weapon);
        }

        return weapon;
    }

    private void Select(GamePlayer player, GameEntity weapon)
    {
        if (player.Inventory.ActiveWeapon is { } previous && previous != weapon)
        {
            scripts.Call(previous, "Holster", weapon.Value);
        }

        player.Inventory.ActiveWeapon = weapon;
        scripts.Call(weapon, "Deploy");
    }

    private void Strip(GamePlayer player, GameEntity weapon)
    {
        if (player.Inventory.ActiveWeapon == weapon)
        {
            player.Inventory.ActiveWeapon = null;
        }

        entities.Remove(weapon);
    }
}
