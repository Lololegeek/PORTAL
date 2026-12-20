using System.Numerics;
using Portal.GMod.Entities.Libraries;
using Portal.GMod.Types;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Effects;

/// <summary>
/// Provides <c>EffectData</c>, the <c>CEffectData</c> type and <c>util.Effect</c>. Drawing effects needs a game
/// engine: dispatched effects are kept for the host, and scripted effects do not run.
/// </summary>
internal sealed class EffectDataType(MetaTableRegistry registry, GeometryLibrary geometry, EntityTypes types) : ILuaLibrary
{
    private const string TypeName = "CEffectData";
    private const int TypeId = 16;

    /// <summary>The integer values, which all share the same accessors.</summary>
    private static readonly string[] _integers =
        ["Attachment", "Color", "DamageType", "EntIndex", "Flags", "HitBox", "MaterialIndex", "SurfaceProp"];

    private readonly List<DispatchedEffect> _dispatched = [];

    /// <summary>The effects dispatched so far, oldest first.</summary>
    public IReadOnlyList<DispatchedEffect> Dispatched => _dispatched;

    public void Install(ILuaExecutionContext context)
    {
        _dispatched.Clear();
        var metatable = context.CreateTable();
        registry.AddHostType(TypeName, TypeId, metatable);
        metatable[ScriptValue.FromText("__index")] = ScriptValue.FromTable(metatable);
        metatable[ScriptValue.FromText("MetaName")] = ScriptValue.FromText(TypeName);
        context.Register("EffectData", _ => [context.CreateUserData(new EffectData(), metatable)]);
        context.Register("util.Effect", arguments =>
        {
            var name = LuaText.Decode(arguments.GetString(0));
            _dispatched.Add(new DispatchedEffect(name, Get(arguments, 1).Clone()));
            return [];
        });

        AddVector("Origin", data => data.Origin, (data, value) => data.Origin = value, geometry.CreateVector, geometry.GetVector);
        AddVector("Start", data => data.Start, (data, value) => data.Start = value, geometry.CreateVector, geometry.GetVector);
        AddVector("Normal", data => data.Normal, (data, value) => data.Normal = value, geometry.CreateVector, geometry.GetVector);
        AddVector("Angles", data => data.Angles, (data, value) => data.Angles = value, geometry.CreateAngle, geometry.GetAngle);
        AddNumber("Magnitude", data => data.Magnitude, (data, value) => data.Magnitude = value);
        AddNumber("Scale", data => data.Scale, (data, value) => data.Scale = value);
        AddNumber("Radius", data => data.Radius, (data, value) => data.Radius = value);
        foreach (var name in _integers)
        {
            AddNumber(
                name,
                data => data.Integers.GetValueOrDefault(name),
                (data, value) => data.Integers[name] = EngineInteger.From(value));
        }

        Add("GetEntity", (data, _) => types.ToValue(data.Entity));
        Add("SetEntity", (data, arguments) =>
        {
            data.Entity = EntityTypes.GetOptional(arguments, 1);
            return ScriptValue.Nil;
        });

        void Add(string name, Func<EffectData, HostCallArguments, ScriptValue> method) =>
            metatable[ScriptValue.FromText(name)] = ScriptValue.FromFunction(context.CreateFunction(name, arguments =>
            {
                var result = method(Get(arguments, 0), arguments);
                return result.IsNil ? [] : [result];
            }));

        void AddNumber(string name, Func<EffectData, double> get, Action<EffectData, double> set)
        {
            Add($"Get{name}", (data, _) => ScriptValue.FromNumber(get(data)));
            Add($"Set{name}", (data, arguments) =>
            {
                set(data, arguments.GetNumber(1));
                return ScriptValue.Nil;
            });
        }

        void AddVector(
            string name,
            Func<EffectData, Vector3> get,
            Action<EffectData, Vector3> set,
            Func<Vector3, ScriptValue> create,
            Func<HostCallArguments, int, Vector3> read)
        {
            Add($"Get{name}", (data, _) => create(get(data)));
            Add($"Set{name}", (data, arguments) =>
            {
                set(data, read(arguments, 1));
                return ScriptValue.Nil;
            });
        }
    }

    private static EffectData Get(HostCallArguments arguments, int index) =>
        arguments[index].TryGetHostObject<EffectData>(out var data) ? data : throw arguments.BadArgument(index, TypeName);
}
