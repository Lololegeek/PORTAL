using System.Numerics;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the colors of the player model and of its weapons: vectors whose components go from 0 to 1. Player
/// classes set them at each spawn; the initial white was not compared with Garry's Mod.
/// </summary>
internal sealed class PlayerColorMethods(EntityTypes types, GeometryLibrary geometry) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        Add("PlayerColor", player => player.PlayerColor, (player, color) => player.PlayerColor = color);
        Add("WeaponColor", player => player.WeaponColor, (player, color) => player.WeaponColor = color);
    }

    private void Add(string name, Func<GamePlayer, Vector3> get, Action<GamePlayer, Vector3> set)
    {
        types.AddPlayerMethod($"Get{name}", (player, _) => [geometry.CreateVector(get(player))]);
        types.AddPlayerMethod($"Set{name}", (player, arguments) =>
        {
            set(player, geometry.GetVector(arguments, 1));
            return [];
        });
    }
}
