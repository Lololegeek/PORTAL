using System.Numerics;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about the box that a player occupies. The game uses it; scripts read it back.</summary>
internal sealed class PlayerHullMethods(EntityTypes types, GeometryLibrary geometry) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("GetHull", (player, _) =>
            [geometry.CreateVector(player.Movement.HullMin), geometry.CreateVector(player.Movement.HullMax)]);
        types.AddPlayerMethod("GetHullDuck", (player, _) =>
            [geometry.CreateVector(player.Movement.DuckHullMin), geometry.CreateVector(player.Movement.DuckHullMax)]);
        types.AddPlayerMethod("SetHull", (player, arguments) =>
        {
            (player.Movement.HullMin, player.Movement.HullMax) = GetBox(arguments);
            return [];
        });
        types.AddPlayerMethod("SetHullDuck", (player, arguments) =>
        {
            (player.Movement.DuckHullMin, player.Movement.DuckHullMax) = GetBox(arguments);
            return [];
        });
        types.AddPlayerMethod("ResetHull", (player, _) =>
        {
            player.Movement.ResetHull();
            return [];
        });
    }

    private (Vector3 Min, Vector3 Max) GetBox(HostCallArguments arguments) =>
        (geometry.GetVector(arguments, 1), geometry.GetVector(arguments, 2));
}
