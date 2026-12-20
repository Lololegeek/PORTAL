using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods that tell what an entity is. Most of them accept <c>NULL</c>.</summary>
internal sealed class IdentityMethods(EntityTypes types) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        AddTest("IsValid", entity => !entity.IsWorld);
        AddTest("IsWorld", entity => entity.IsWorld);
        AddTest("IsPlayer", entity => entity is GamePlayer);
        AddTest("IsWeapon", entity =>
            entity.ScriptedKind == ScriptedKind.Weapon || EntityKind.IsWeapon(entity.ClassName));
        AddTest("IsNPC", entity => EntityKind.IsNpc(entity.ClassName));
        AddTest("IsVehicle", entity => EntityKind.IsVehicle(entity.ClassName));
        AddTest("IsRagdoll", entity => EntityKind.IsRagdoll(entity.ClassName));
        types.AddNullableMethod("EntIndex", entity => ScriptValue.FromNumber(entity?.Index ?? 0));
        types.AddNullableMethod(
            "GetTable",
            entity => entity is null ? ScriptValue.Nil : ScriptValue.FromTable(entity.Fields));

        types.AddServerMethod(
            "IsConstraint",
            (entity, _) => [ScriptValue.FromBoolean(EntityKind.IsConstraint(entity.ClassName))]);
        types.AddMethod("GetClass", (entity, _) => [ScriptValue.FromText(entity.ClassName)]);
        types.AddMethod("GetCreationID", (entity, _) => [ScriptValue.FromNumber(entity.CreationId)]);
        types.AddMethod(
            "GetCreationTime",
            (entity, _) => [ScriptValue.FromNumber(entity.CreationTime.TotalSeconds)]);
    }

    private void AddTest(string name, Func<GameEntity, bool> test) =>
        types.AddNullableMethod(name, entity => ScriptValue.FromBoolean(entity is not null && test(entity)));
}
