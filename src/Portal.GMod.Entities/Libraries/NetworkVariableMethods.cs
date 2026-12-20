using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Networking;
using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the network variables of entities, such as <c>SetNWInt</c> and <c>GetNW2String</c>.</summary>
internal sealed class NetworkVariableMethods(
    EntityTypes types,
    NetworkTypes networkTypes,
    EngineEvents events) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        InstallFamily(context, "NW", networkTypes.All, entity => entity.NetworkVariables);
        InstallFamily(context, "NW2", [.. networkTypes.All, networkTypes.Any], entity => entity.NetworkVariables2);
    }

    private void InstallFamily(
        ILuaExecutionContext context,
        string prefix,
        IEnumerable<NetworkType> family,
        Func<GameEntity, NetworkVariables> getVariables)
    {
        foreach (var type in family)
        {
            types.AddMethod($"Get{prefix}{type.Name}", (entity, arguments) =>
                [networkTypes.Read(getVariables(entity), type, arguments, 1)]);
            types.AddMethod($"Set{prefix}{type.Name}", (entity, arguments) =>
            {
                var value = networkTypes.Copy(type.Read(arguments, 2));
                Change(entity, getVariables(entity), arguments.GetString(1), value);
                return [];
            });
        }

        types.AddMethod($"Set{prefix}VarProxy", (entity, arguments) =>
        {
            getVariables(entity).SetProxy(arguments.GetString(1), arguments.GetFunction(2));
            return [];
        });
        types.AddMethod($"Get{prefix}VarProxy", (entity, arguments) =>
            [getVariables(entity).GetProxy(arguments.GetString(1)) is { } proxy
                ? ScriptValue.FromFunction(proxy)
                : ScriptValue.Nil]);
        types.AddMethod($"Get{prefix}VarTable", (entity, _) =>
        {
            var table = context.CreateTable();
            foreach (var (name, value) in getVariables(entity).Values)
            {
                table[ScriptValue.FromByteString(name)] = networkTypes.Copy(value);
            }

            return [ScriptValue.FromTable(table)];
        });
    }

    private void Change(GameEntity entity, NetworkVariables variables, string name, ScriptValue value)
    {
        var previous = variables.Get(name);
        variables.Set(name, value);
        if (!NetworkTypes.AreEqual(previous, value) && variables.GetProxy(name) is { } proxy)
        {
            events.Invoke(
                proxy,
                null,
                entity.Value,
                ScriptValue.FromByteString(name),
                previous,
                networkTypes.Copy(value));
        }
    }
}
