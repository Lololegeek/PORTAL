using System.Numerics;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.GMod.Types.Angles;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about the team, the score, the armor and the view of a player.</summary>
internal sealed class PlayerStateMethods(EntityTypes types, GeometryLibrary geometry) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("Alive", (player, _) => [ScriptValue.FromBoolean(player.IsAlive)]);

        AddNumber("Team", player => player.Team);
        AddSetter("SetTeam", (player, value) => player.Team = Math.Clamp(value, short.MinValue, short.MaxValue));
        AddNumber("Frags", player => player.Frags);
        AddSetter("SetFrags", (player, value) => player.Frags = value);
        AddSetter("AddFrags", (player, value) => player.Frags += value);
        AddNumber("Deaths", player => player.Deaths);
        AddSetter("SetDeaths", (player, value) => player.Deaths = value);
        AddSetter("AddDeaths", (player, value) => player.Deaths += value);
        AddNumber("Armor", player => player.Armor);
        AddSetter("SetArmor", (player, value) => player.Armor = value);
        AddNumber("GetMaxArmor", player => player.MaxArmor);
        AddSetter("SetMaxArmor", (player, value) => player.MaxArmor = value);

        types.AddPlayerMethod("GetShootPos", (player, _) => [geometry.CreateVector(player.EyePosition)]);
        types.AddPlayerMethod("GetAimVector", (player, _) =>
            [geometry.CreateVector(AngleMath.ToBasis(player.EyeAngles).Forward)]);
        types.AddPlayerMethod("SetEyeAngles", (player, arguments) =>
        {
            player.EyeAngles = geometry.GetAngle(arguments, 1);
            context.Charge(player.GetDescendants().Count);

            // The body only turns around.
            player.MoveTo(player.WorldTransform with { Angles = new Vector3(0, player.EyeAngles.Y, 0) });
            return [];
        });
    }

    private void AddNumber(string name, Func<GamePlayer, int> get) =>
        types.AddPlayerMethod(name, (player, _) => [ScriptValue.FromNumber(get(player))]);

    private void AddSetter(string name, Action<GamePlayer, int> set) =>
        types.AddServerPlayerMethod(name, (player, arguments) =>
        {
            set(player, EngineInteger.From(arguments.GetNumber(1)));
            return [];
        });
}
