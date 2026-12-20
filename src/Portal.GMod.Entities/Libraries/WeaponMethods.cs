using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods of the <c>Weapon</c> type that keep state. Animations need a game engine.</summary>
internal sealed class WeaponMethods(EntityTypes types, ScriptedEntities scripts) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddWeaponMethod("GetHoldType", (weapon, _) => [ScriptValue.FromByteString(weapon.Weapon.HoldType)]);
        types.AddWeaponMethod("SetHoldType", (weapon, arguments) =>
        {
            var holdType = arguments.GetString(1);
            weapon.Weapon.HoldType = holdType;

            // Scripted weapons translate the hold type into animations.
            scripts.Call(weapon, "SetWeaponHoldType", ScriptValue.FromByteString(holdType));
            return [];
        });
        AddTime("NextPrimaryFire", weapon => weapon.Weapon.NextPrimaryFire, (weapon, time) => weapon.Weapon.NextPrimaryFire = time);
        AddTime(
            "NextSecondaryFire",
            weapon => weapon.Weapon.NextSecondaryFire,
            (weapon, time) => weapon.Weapon.NextSecondaryFire = time);
    }

    private void AddTime(string name, Func<Model.GameEntity, double> get, Action<Model.GameEntity, double> set)
    {
        types.AddWeaponMethod($"Get{name}", (weapon, _) => [ScriptValue.FromNumber(get(weapon))]);
        types.AddWeaponMethod($"Set{name}", (weapon, arguments) =>
        {
            set(weapon, arguments.GetNumber(1));
            return [];
        });
    }
}
