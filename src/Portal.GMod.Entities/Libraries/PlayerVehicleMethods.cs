using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides what scripts read of the vehicle of a player. Seating a player needs a game engine, so in the
/// simulated world no player is ever in a vehicle; <c>EnterVehicle</c> raises a compatibility error.
/// </summary>
internal sealed class PlayerVehicleMethods(EntityTypes types) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddPlayerMethod("InVehicle", (_, _) => [ScriptValue.FromBoolean(false)]);
        types.AddPlayerMethod("GetVehicle", (_, _) => [types.Null]);
    }
}
