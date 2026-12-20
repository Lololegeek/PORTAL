using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about how a player moves.</summary>
internal sealed class PlayerMovementMethods(EntityTypes types) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        AddNumber("WalkSpeed", movement => movement.WalkSpeed, (movement, value) => movement.WalkSpeed = value);
        AddNumber("RunSpeed", movement => movement.RunSpeed, (movement, value) => movement.RunSpeed = value);
        AddNumber("SlowWalkSpeed", movement => movement.SlowWalkSpeed, (movement, value) => movement.SlowWalkSpeed = value);
        AddNumber(
            "CrouchedWalkSpeed",
            movement => movement.CrouchedWalkSpeed,
            (movement, value) => movement.CrouchedWalkSpeed = value);
        AddNumber("DuckSpeed", movement => movement.DuckSpeed, (movement, value) => movement.DuckSpeed = value);
        AddNumber("UnDuckSpeed", movement => movement.UnDuckSpeed, (movement, value) => movement.UnDuckSpeed = value);
        AddNumber("JumpPower", movement => movement.JumpPower, (movement, value) => movement.JumpPower = value);
        AddNumber("Gravity", movement => movement.Gravity, (movement, value) => movement.Gravity = value);
        AddNumber(
            "LadderClimbSpeed",
            movement => movement.LadderClimbSpeed,
            (movement, value) => movement.LadderClimbSpeed = value);
        AddNumber("MaxSpeed", movement => movement.MaxSpeed, (movement, value) => movement.MaxSpeed = value);

        AddFlag("GetAvoidPlayers", "SetAvoidPlayers", movement => movement.AvoidsPlayers, (movement, value) => movement.AvoidsPlayers = value);
        AddFlag(
            "GetNoCollideWithTeammates",
            "SetNoCollideWithTeammates",
            movement => movement.IgnoresTeammates,
            (movement, value) => movement.IgnoresTeammates = value);
        AddFlag(
            "CanUseFlashlight",
            "AllowFlashlight",
            movement => movement.CanUseFlashlight,
            (movement, value) => movement.CanUseFlashlight = value);
        AddFlag(
            "ShouldDropWeapon",
            "ShouldDropWeapon",
            movement => movement.DropsWeaponOnDeath,
            (movement, value) => movement.DropsWeaponOnDeath = value);
    }

    private void AddNumber(string name, Func<PlayerMovement, double> get, Action<PlayerMovement, double> set)
    {
        types.AddPlayerMethod($"Get{name}", (player, _) => [ScriptValue.FromNumber(get(player.Movement))]);
        types.AddPlayerMethod($"Set{name}", (player, arguments) =>
        {
            set(player.Movement, arguments.GetNumber(1));
            return [];
        });
    }

    /// <summary>Some flags have one method for both: without an argument, it reads the flag.</summary>
    private void AddFlag(string getter, string setter, Func<PlayerMovement, bool> get, Action<PlayerMovement, bool> set)
    {
        types.AddPlayerMethod(setter, (player, arguments) =>
        {
            if (getter == setter && arguments.Count < 2)
            {
                return [ScriptValue.FromBoolean(get(player.Movement))];
            }

            set(player.Movement, arguments[1].IsTruthy);
            return [];
        });
        if (getter != setter)
        {
            types.AddPlayerMethod(getter, (player, _) => [ScriptValue.FromBoolean(get(player.Movement))]);
        }
    }
}
