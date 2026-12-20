using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about the player class, the hands, the crosshair and spectating.</summary>
internal sealed class PlayerRoleMethods(EntityTypes types) : ILuaLibrary
{
    /// <summary><c>OBS_MODE_NONE</c>: the player plays.</summary>
    private const int Playing = 0;

    /// <summary><c>OBS_MODE_ROAMING</c>: the player flies around.</summary>
    private const int Roaming = 6;

    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("GetClassID", (player, _) => [ScriptValue.FromNumber(player.ClassId)]);
        types.AddPlayerMethod("SetClassID", (player, arguments) =>
        {
            player.ClassId = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });

        types.AddServerPlayerMethod("CrosshairEnable", (player, _) =>
        {
            player.IsCrosshairEnabled = true;
            return [];
        });
        types.AddServerPlayerMethod("CrosshairDisable", (player, _) =>
        {
            player.IsCrosshairEnabled = false;
            return [];
        });

        types.AddPlayerMethod("GetViewModel", (player, arguments) =>
        {
            var index = EngineInteger.From(arguments.GetOptionalNumber(1) ?? 0);
            return [types.ToValue(index is >= 0 and < 3 ? player.ViewModels[index] : null)];
        });

        types.AddPlayerMethod("DrawWorldModel", (player, arguments) =>
        {
            player.DrawsWorldModel = arguments[1].IsTruthy;
            return [];
        });
        types.AddPlayerMethod("DrawViewModel", (player, arguments) =>
        {
            player.DrawsViewModel = arguments[1].IsTruthy;
            return [];
        });

        types.AddPlayerMethod("GetHands", (player, _) => [types.ToValue(player.Hands)]);
        types.AddServerPlayerMethod("SetHands", (player, arguments) =>
        {
            player.Hands = EntityTypes.GetOptional(arguments, 1);
            return [];
        });

        types.AddPlayerMethod("GetObserverMode", (player, _) => [ScriptValue.FromNumber(player.ObserverMode)]);
        types.AddPlayerMethod("GetObserverTarget", (player, _) => [types.ToValue(player.ObserverTarget)]);
        types.AddServerPlayerMethod("Spectate", (player, arguments) =>
        {
            player.ObserverMode = EngineInteger.From(arguments.GetOptionalNumber(1) ?? Roaming);
            return [];
        });
        types.AddServerPlayerMethod("SpectateEntity", (player, arguments) =>
        {
            player.ObserverTarget = EntityTypes.GetOptional(arguments, 1);
            return [];
        });
        types.AddServerPlayerMethod("UnSpectate", (player, _) =>
        {
            player.ObserverMode = Playing;
            player.ObserverTarget = null;
            return [];
        });
    }
}
