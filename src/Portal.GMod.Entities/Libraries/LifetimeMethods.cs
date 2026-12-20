using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods that spawn and remove an entity.</summary>
internal sealed class LifetimeMethods(
    EntityTypes types,
    EntityManager entities,
    PlayerManager players,
    ScriptedEntities scripts) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("Spawn", (entity, _) =>
        {
            if (entity is GamePlayer player)
            {
                players.Spawn(player);
            }
            else
            {
                entity.Body.Spawn();
                scripts.OnSpawned(entity);
            }

            return [];
        });
        types.AddMethod("Remove", (entity, _) =>
        {
            entities.Remove(entity);
            return [];
        });
        types.AddMethod(
            "IsMarkedForDeletion",
            (entity, _) => [ScriptValue.FromBoolean(entity.IsMarkedForDeletion)]);

        types.AddMethod("CallOnRemove", (entity, arguments) => AddCallback(context, entity, arguments));
        types.AddMethod("RemoveCallOnRemove", (entity, arguments) =>
        {
            entity.RemovalCallbacks.RemoveAll(callback => callback.Identifier == arguments[1]);
            return [];
        });
    }

    private static ScriptValue[] AddCallback(
        ILuaExecutionContext context,
        GameEntity entity,
        HostCallArguments arguments)
    {
        var callback = new RemovalCallback(
            arguments[1].IsNil ? throw arguments.BadArgument(1, "identifier") : arguments[1],
            arguments.GetFunction(2),
            arguments.From(3),
            context.CurrentScript);

        context.Charge(entity.RemovalCallbacks.Count);
        var index = entity.RemovalCallbacks.FindIndex(other => other.Identifier == callback.Identifier);
        if (index < 0)
        {
            entity.RemovalCallbacks.Add(callback);
        }
        else
        {
            entity.RemovalCallbacks[index] = callback;
        }

        return [];
    }
}
