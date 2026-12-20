using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Management;

/// <summary>
/// Creates the entities of a map. The engine uses some of them while compiling or loading the map and does not keep
/// them; they are not created either.
/// </summary>
internal sealed class MapLoader(EntityManager entities, KeyValueWriter keyValues, ScriptedEntities scripts)
{
    /// <summary>The number of the first entity of a map, according to the wiki.</summary>
    private const int FirstMapCreationId = 1234;

    private const string WorldClass = "worldspawn";

    public void Load(IReadOnlyList<MapEntity> map)
    {
        for (var i = 0; i < map.Count; i++)
        {
            var definition = map[i];
            if (IsDiscarded(definition))
            {
                continue;
            }

            var isWorld = definition.ClassName.Equals(WorldClass, StringComparison.OrdinalIgnoreCase);
            if ((isWorld ? entities.Find(0) : entities.Create(definition.ClassName)) is not { } entity)
            {
                continue;
            }

            entity.MapCreationId = FirstMapCreationId + i;
            foreach (var (key, value) in definition.KeyValues)
            {
                if (!key.Equals("classname", StringComparison.OrdinalIgnoreCase))
                {
                    keyValues.Write(entity, LuaText.Encode(key), LuaText.Encode(value));
                }
            }

            if (!isWorld)
            {
                entity.Body.Spawn();
                scripts.OnSpawned(entity);
            }
        }
    }

    /// <summary>
    /// Nodes become the navigation graph, and decals and lights without a name become part of the map. The list
    /// follows the Source SDK and was not compared with a running server.
    /// </summary>
    private static bool IsDiscarded(MapEntity entity)
    {
        var className = entity.ClassName;
        return className.Length == 0
            || className.StartsWith("info_node", StringComparison.OrdinalIgnoreCase)
            || className.Equals("info_hint", StringComparison.OrdinalIgnoreCase)
            || (entity.TargetName.Length == 0 && className.ToLowerInvariant() is "infodecal" or "light" or "light_spot");
    }
}
