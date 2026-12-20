namespace Portal.GMod.Entities.Model;

/// <summary>Recognizes the families of engine entities by the prefix Garry's Mod gives to their classes.</summary>
internal static class EntityKind
{
    public static bool IsWeapon(string className) => HasPrefix(className, "weapon_");

    public static bool IsNpc(string className) => HasPrefix(className, "npc_");

    public static bool IsVehicle(string className) => HasPrefix(className, "prop_vehicle_");

    public static bool IsRagdoll(string className) => className == "prop_ragdoll";

    private static bool HasPrefix(string className, string prefix) =>
        className.StartsWith(prefix, StringComparison.Ordinal);
}
