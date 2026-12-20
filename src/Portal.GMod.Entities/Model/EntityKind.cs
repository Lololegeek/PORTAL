namespace Portal.GMod.Entities.Model;

/// <summary>Recognizes the families of engine entities by the prefix Garry's Mod gives to their classes.</summary>
internal static class EntityKind
{
    public static bool IsWeapon(string className) => HasPrefix(className, "weapon_");

    public static bool IsNpc(string className) => HasPrefix(className, "npc_");

    public static bool IsVehicle(string className) => HasPrefix(className, "prop_vehicle_");

    public static bool IsRagdoll(string className) => className == "prop_ragdoll";

    /// <summary>
    /// The classes of the Source SDK that derive from its constraint class. The wiki notes that <c>phys_spring</c>,
    /// <c>phys_slideconstraint</c>, <c>phys_torque</c> and <c>logic_collision_pair</c> are not among them.
    /// </summary>
    public static bool IsConstraint(string className) => className is "phys_constraint" or "phys_hinge"
        or "phys_ballsocket" or "phys_ragdollconstraint" or "phys_lengthconstraint" or "phys_pulleyconstraint";

    private static bool HasPrefix(string className, string prefix) =>
        className.StartsWith(prefix, StringComparison.Ordinal);
}
