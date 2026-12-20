using Portal.GMod.Entities.Model;
using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Scripting;

/// <summary>Gives entities the behaviour of their Lua class.</summary>
internal sealed class ScriptedEntities(EngineEvents events, ThinkScheduler thinking)
{
    /// <summary>Finds a class. Like the engine, it asks the Lua libraries, which addons can extend.</summary>
    public ScriptedClass? FindClass(string className)
    {
        var name = ScriptValue.FromText(className);
        if (events.CallLibrary("scripted_ents", "Get", name).TryGetTable(out var entity))
        {
            return new ScriptedClass(ScriptedKind.Entity, entity);
        }

        return events.CallLibrary("weapons", "Get", name).TryGetTable(out var weapon)
            ? new ScriptedClass(ScriptedKind.Weapon, weapon)
            : null;
    }

    /// <summary>Copies the members of a class into an entity.</summary>
    public static void Attach(GameEntity entity, ScriptedClass definition)
    {
        entity.ScriptedKind = definition.Kind;
        foreach (var (key, value) in definition.Members.Entries)
        {
            entity.Fields[key] = value;
        }
    }

    /// <summary>Lets an entity declare its network variables.</summary>
    public void SetUpDataTables(GameEntity entity)
    {
        if (entity.IsScripted)
        {
            Call(entity, "InstallDataTable");
            Call(entity, "SetupDataTables");
        }
    }

    /// <summary>Starts the life of an entity, the first time it spawns.</summary>
    public void OnSpawned(GameEntity entity)
    {
        if (!entity.IsScripted || entity.HasSpawned)
        {
            return;
        }

        entity.HasSpawned = true;
        Call(entity, "Initialize");
        if (entity.ScriptedKind == ScriptedKind.Entity)
        {
            thinking.Start(entity);
        }
    }

    /// <summary>Calls a method of the entity, if it is scripted and has this method.</summary>
    /// <returns>The first value it returned, or <c>nil</c>.</returns>
    public ScriptValue Call(GameEntity entity, string method, params ScriptValue[] arguments) =>
        entity.IsScripted && FindMethod(entity, method) is { } function
            ? events.Invoke(function, null, [entity.Value, .. arguments])
            : ScriptValue.Nil;

    /// <summary>
    /// Finds a method. The class comes first: from Lua, <c>entity.Use</c> is the engine method that calls
    /// <c>ENT:Use</c>, and not <c>ENT:Use</c> itself.
    /// </summary>
    private ILuaFunction? FindMethod(GameEntity entity, string name) =>
        entity.Fields[ScriptValue.FromText(name)].TryGetFunction(out var function)
            ? function
            : events.FindMethod(entity.Value, name);
}
