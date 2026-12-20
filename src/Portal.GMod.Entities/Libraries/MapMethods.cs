using Portal.GMod.Entities.Management;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the functions that tell which entities the map created.</summary>
internal sealed class MapMethods(EntityTypes types, EntityManager entities) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("MapCreationID", (entity, _) => [ScriptValue.FromNumber(entity.MapCreationId)]);
        types.AddMethod("CreatedByMap", (entity, _) => [ScriptValue.FromBoolean(entity.MapCreationId >= 0)]);
        context.Register("ents.GetMapCreatedEntity", arguments =>
        {
            var id = EngineInteger.From(arguments.GetNumber(0));
            context.Charge(entities.Count);
            return [types.ToValue(entities.All.FirstOrDefault(entity => entity.MapCreationId == id))];
        });
    }
}
