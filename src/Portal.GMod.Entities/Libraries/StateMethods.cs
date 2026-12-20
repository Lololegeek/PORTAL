using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about the health, the owner, the names and the flags of an entity.</summary>
internal sealed class StateMethods(EntityTypes types, ScriptedEntities scripts) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("Health", (entity, _) => [ScriptValue.FromNumber(entity.Health)]);
        types.AddMethod("SetHealth", (entity, arguments) =>
        {
            entity.Health = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });
        types.AddMethod("GetMaxHealth", (entity, _) => [ScriptValue.FromNumber(entity.MaxHealth)]);
        types.AddServerMethod("SetMaxHealth", (entity, arguments) =>
        {
            entity.MaxHealth = EngineInteger.From(arguments.GetNumber(1));
            return [];
        });

        types.AddMethod("GetOwner", (entity, _) => [types.ToValue(entity.Owner)]);
        types.AddMethod("SetOwner", (entity, arguments) =>
        {
            entity.Owner = EntityTypes.GetOptional(arguments, 1);
            return [];
        });

        InstallNames(context);
        InstallFlags();
    }

    private void InstallNames(ILuaExecutionContext context)
    {
        types.AddServerMethod("GetName", (entity, _) => [ScriptValue.FromByteString(entity.TargetName)]);
        types.AddServerMethod("SetName", (entity, arguments) =>
        {
            entity.TargetName = arguments.GetString(1);
            return [];
        });

        types.AddMethod("SetKeyValue", (entity, arguments) =>
        {
            var key = arguments.GetString(1);
            var value = arguments.GetString(2);
            ScriptValue[] pair = [ScriptValue.FromByteString(key), ScriptValue.FromByteString(value)];
            if (scripts.Call(entity, "KeyValue", pair).IsTruthy)
            {
                // The entity handled the value itself.
                return [];
            }

            scripts.Call(entity, "SetNetworkKeyValue", pair);
            entity.KeyValues[key] = pair[1];
            if (key.Equals("targetname", StringComparison.OrdinalIgnoreCase))
            {
                entity.TargetName = value;
            }

            return [];
        });
        types.AddServerMethod("GetKeyValues", (entity, _) =>
        {
            var table = context.CreateTable();
            foreach (var (key, value) in entity.KeyValues)
            {
                table[ScriptValue.FromByteString(key)] = value;
            }

            return [ScriptValue.FromTable(table)];
        });
    }

    /// <summary>Only <c>Remove</c> can change the deletion mark, since it also schedules the deletion.</summary>
    private void InstallFlags()
    {
        types.AddMethod("GetFlags", (entity, _) => [ScriptValue.FromNumber((int)entity.Flags)]);
        types.AddMethod("IsFlagSet", (entity, arguments) =>
            [ScriptValue.FromBoolean((entity.Flags & GetFlags(arguments)) != 0)]);
        types.AddMethod("AddFlags", (entity, arguments) =>
        {
            entity.Flags |= GetFlags(arguments) & ~EntityFlags.KillMe;
            return [];
        });
        types.AddMethod("RemoveFlags", (entity, arguments) =>
        {
            entity.Flags &= ~GetFlags(arguments) | EntityFlags.KillMe;
            return [];
        });
    }

    private static EntityFlags GetFlags(HostCallArguments arguments) =>
        (EntityFlags)EngineInteger.From(arguments.GetNumber(1));
}
