using System.Numerics;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides <c>Entity</c> and the <c>ents</c> library.</summary>
internal sealed class EntityFunctions(
    EntityTypes types,
    EntityManager entities,
    GeometryLibrary geometry,
    ScriptRealm realm) : ILuaLibrary
{
    private const int InstructionsPerCreation = 50;

    public void Install(ILuaExecutionContext context)
    {
        context.Register("Entity", FindByIndex);
        context.Register("ents.GetByIndex", FindByIndex);
        context.Register("ents.GetAll", _ => [types.ToList(entities.All)]);
        context.Register("ents.GetCount", arguments =>
        {
            context.Charge(entities.Count);
            var count = arguments[0].IsTruthy
                ? entities.Count
                : entities.All.Count(entity => !entity.IsMarkedForDeletion);
            return [ScriptValue.FromNumber(count)];
        });

        if (realm == ScriptRealm.Server)
        {
            context.Register("ents.Create", arguments => Create(context, arguments));
        }

        InstallSearches(context);
    }

    private void InstallSearches(ILuaExecutionContext context)
    {
        Register("FindByClass", arguments =>
        {
            var pattern = LuaText.Decode(arguments.GetString(0));
            return entity => ClassPattern.IsMatch(pattern, entity.ClassName);
        });
        Register("FindByModel", arguments =>
        {
            var pattern = LuaText.Decode(arguments.GetString(0));
            return entity => entity.Body.Model is { } model && ClassPattern.IsMatch(pattern, model);
        });
        Register("FindByName", arguments =>
        {
            var name = arguments.GetString(0);
            return entity => name.Length > 0 && entity.TargetName.Equals(name, StringComparison.OrdinalIgnoreCase);
        });
        Register("FindInSphere", arguments =>
        {
            var center = geometry.GetVector(arguments, 0);
            var radius = arguments.GetNumber(1);
            return entity => !entity.IsWorld && Vector3.Distance(center, entity.Body.Position) <= radius;
        });
        Register("FindInBox", arguments =>
        {
            var first = geometry.GetVector(arguments, 0);
            var second = geometry.GetVector(arguments, 1);
            var (low, high) = (Vector3.Min(first, second), Vector3.Max(first, second));
            return entity => !entity.IsWorld
                && Vector3.Clamp(entity.Body.Position, low, high) == entity.Body.Position;
        });

        void Register(string name, Func<HostCallArguments, Func<GameEntity, bool>> createFilter) =>
            context.Register($"ents.{name}", arguments =>
            {
                var filter = createFilter(arguments);
                context.Charge(entities.Count);
                return [types.ToList(entities.All.Where(filter))];
            });
    }

    private ScriptValue[] FindByIndex(HostCallArguments arguments) =>
        [types.ToValue(entities.Find(EngineInteger.From(arguments.GetNumber(0))))];

    private ScriptValue[] Create(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var className = LuaText.Decode(arguments.GetString(0));
        context.Charge(InstructionsPerCreation);
        return [types.ToValue(className.Length == 0 ? null : entities.Create(className))];
    }
}
