using System.Numerics;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.GMod.Types.Triplets;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides <c>util.IsInWorld</c> and <c>Entity:IsInWorld</c>. Without the geometry of the map, only its bounds are
/// checked: the <c>world_mins</c> and <c>world_maxs</c> key values of the map. Walls are not. A map without bounds
/// contains every position.
/// </summary>
internal sealed class WorldBoundsFunctions(
    EntityTypes types,
    EntityManager entities,
    GeometryLibrary geometry,
    ScriptRealm realm)
    : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        if (realm != ScriptRealm.Server)
        {
            return;
        }

        context.Register("util.IsInWorld", arguments =>
            [ScriptValue.FromBoolean(Contains(geometry.GetVector(arguments, 0)))]);
        types.AddServerMethod("IsInWorld", (entity, _) => [ScriptValue.FromBoolean(Contains(entity.Body.Position))]);
    }

    private bool Contains(Vector3 position)
    {
        if (entities.Find(0) is not { } map
            || GetBound(map, "world_mins") is not { } min
            || GetBound(map, "world_maxs") is not { } max)
        {
            return true;
        }

        return Vector3.Clamp(position, min, max) == position;
    }

    private static Vector3? GetBound(GameEntity map, string key) =>
        map.KeyValues.TryGetValue(key, out var value) && value.TryGetByteString(out var text)
            ? TripletParser.Parse(LuaText.Decode(text))
            : null;
}
