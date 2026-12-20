using System.Numerics;
using Portal.GMod.Entities.Libraries;
using Portal.GMod.Types;
using Portal.GMod.Types.Angles;
using Portal.GMod.Types.Triplets;
using Portal.GMod.Types.Vectors;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Networking;

/// <summary>The types a network variable can have.</summary>
internal sealed class NetworkTypes
{
    private readonly GeometryLibrary _geometry;

    public NetworkTypes(GeometryLibrary geometry, EntityTypes entities)
    {
        _geometry = geometry;
        All =
        [
            CreateNumber("Int"),
            CreateNumber("Float"),
            new("String", ReadString, value => value.Kind == ScriptValueKind.String, () => ScriptValue.FromText("")),
            new(
                "Bool",
                (arguments, index) => ScriptValue.FromBoolean(arguments[index].IsTruthy),
                value => value.Kind == ScriptValueKind.Boolean,
                () => ScriptValue.FromBoolean(false)),
            CreateTriplet<VectorValue>("Vector", () => geometry.CreateVector(Vector3.Zero)),
            CreateTriplet<AngleValue>("Angle", () => geometry.CreateAngle(Vector3.Zero)),
            new(
                "Entity",
                (arguments, index) => entities.ToValue(EntityTypes.GetOptional(arguments, index)),
                EntityTypes.IsEntity,
                () => entities.Null),
        ];
        Any = new("Var", ReadAny, _ => true, () => ScriptValue.Nil);
    }

    /// <summary>The types with a fixed kind of value.</summary>
    public IReadOnlyList<NetworkType> All { get; }

    /// <summary>The type that holds a value of any other type.</summary>
    public NetworkType Any { get; }

    /// <summary>Copies vectors and angles, so that changing one does not change the variable.</summary>
    public ScriptValue Copy(ScriptValue value)
    {
        if (value.TryGetHostObject<VectorValue>(out var vector))
        {
            return _geometry.CreateVector(vector.Components);
        }

        return value.TryGetHostObject<AngleValue>(out var angle) ? _geometry.CreateAngle(angle.Components) : value;
    }

    /// <summary>Compares two values. Vectors and angles are equal when their components are.</summary>
    public static bool AreEqual(ScriptValue left, ScriptValue right) =>
        left == right
        || (left.TryGetHostObject<Triplet>(out var first)
            && right.TryGetHostObject<Triplet>(out var second)
            && first.GetType() == second.GetType()
            && first.Components == second.Components);

    /// <summary>Gets a variable whose name is an argument. The next argument replaces the default value.</summary>
    public ScriptValue Read(NetworkVariables variables, NetworkType type, HostCallArguments arguments, int index)
    {
        var value = variables.Get(arguments.GetString(index));
        if (!value.IsNil && type.Accepts(value))
        {
            return Copy(value);
        }

        return arguments[index + 1].IsNil ? type.CreateDefault() : arguments[index + 1];
    }

    private static NetworkType CreateNumber(string name) => new(
        name,
        (arguments, index) => ScriptValue.FromNumber(arguments.GetNumber(index)),
        value => value.Kind == ScriptValueKind.Number,
        () => ScriptValue.FromNumber(0));

    private static NetworkType CreateTriplet<T>(string name, Func<ScriptValue> createDefault)
        where T : Triplet
    {
        return new(name, Read, IsTriplet, createDefault);

        ScriptValue Read(HostCallArguments arguments, int index) =>
            IsTriplet(arguments[index]) ? arguments[index] : throw arguments.BadArgument(index, name);

        static bool IsTriplet(ScriptValue value) => value.TryGetHostObject<T>(out _);
    }

    private static ScriptValue ReadString(HostCallArguments arguments, int index) =>
        ScriptValue.FromByteString(arguments.GetString(index));

    private ScriptValue ReadAny(HostCallArguments arguments, int index)
    {
        var value = arguments[index];
        return value.IsNil || All.Any(type => type.Accepts(value))
            ? value
            : throw arguments.BadArgument(index, "type that can be networked");
    }
}
