using System.Numerics;
using Portal.GMod.Types.Angles;
using Portal.GMod.Types.MetaTables;
using Portal.GMod.Types.Triplets;
using Portal.GMod.Types.Vectors;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Types;

/// <summary>Provides the <c>Vector</c> and <c>Angle</c> types.</summary>
/// <param name="registry">The registry that receives their metatables.</param>
public sealed class GeometryLibrary(MetaTableRegistry registry) : ILuaLibrary
{
    private const int VectorTypeId = 10;
    private const int AngleTypeId = 11;

    private readonly TripletType<VectorValue> _vectors = new("Vector", VectorTypeId, "F6", true, "x X r", "y Y g", "z Z b");
    private readonly TripletType<AngleValue> _angles = new("Angle", AngleTypeId, "F3", false, "p pitch x", "y yaw", "r roll z");

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _vectors.Install(context, registry);
        _angles.Install(context, registry);
        InstallVectorMethods();
        InstallAngleMethods();
        context.Register("LerpVector", LerpVector);
        context.Register("LerpAngle", LerpAngle);
        context.Register("LocalToWorld", arguments => Convert(arguments, (space, value) => space.ToWorld(value)));
        context.Register("WorldToLocal", arguments => Convert(arguments, (space, value) => space.ToLocal(value)));
    }

    /// <summary>Creates a <c>Vector</c>. The library must be installed.</summary>
    /// <param name="components">The x, y and z components.</param>
    public ScriptValue CreateVector(Vector3 components) => _vectors.Create(components);

    /// <summary>Creates an <c>Angle</c>. The library must be installed.</summary>
    /// <param name="components">The pitch, yaw and roll.</param>
    public ScriptValue CreateAngle(Vector3 components) => _angles.Create(components);

    /// <summary>Gets a <c>Vector</c> argument.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="index">The zero-based position.</param>
    /// <exception cref="LuaExecutionException">The argument is not a vector.</exception>
    public Vector3 GetVector(HostCallArguments arguments, int index)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        return _vectors.Get(arguments, index).Components;
    }

    /// <summary>Gets an <c>Angle</c> argument.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="index">The zero-based position.</param>
    /// <exception cref="LuaExecutionException">The argument is not an angle.</exception>
    public Vector3 GetAngle(HostCallArguments arguments, int index)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        return _angles.Get(arguments, index).Components;
    }

    private void InstallVectorMethods()
    {
        AddMeasure("Length", vector => vector.Length());
        AddMeasure("LengthSqr", vector => vector.LengthSquared());
        AddMeasure("Length2D", vector => Flatten(vector).Length());
        AddMeasure("Length2DSqr", vector => Flatten(vector).LengthSquared());

        AddMeasure("Dot", Vector3.Dot);
        AddMeasure("DotProduct", Vector3.Dot);
        AddMeasure("Distance", Vector3.Distance);
        AddMeasure("DistToSqr", Vector3.DistanceSquared);
        AddMeasure("Distance2D", (left, right) => Vector2.Distance(Flatten(left), Flatten(right)));
        AddMeasure("Distance2DSqr", (left, right) => Vector2.DistanceSquared(Flatten(left), Flatten(right)));

        _vectors.AddMutator("Negate", (self, _) => -self.Components);
        _vectors.AddMutator("Normalize", (self, _) => AngleMath.NormalizeOrZero(self.Components));
        _vectors.AddMutator("Rotate", (self, arguments) =>
            AngleMath.Rotate(self.Components, _angles.Get(arguments, 1).Components));

        _vectors.AddMethod("GetNegated", (self, _) => [_vectors.Create(-self.Components)]);
        _vectors.AddMethod("GetNormal", GetNormalized);
        _vectors.AddMethod("GetNormalized", GetNormalized);
        _vectors.AddMethod("Cross", (self, arguments) =>
            [_vectors.Create(Vector3.Cross(self.Components, _vectors.Get(arguments, 1).Components))]);
        _vectors.AddMethod("Angle", (self, _) => [_angles.Create(AngleMath.FromDirection(self.Components))]);
        _vectors.AddMethod("AngleEx", (self, arguments) =>
            [_angles.Create(AngleMath.FromDirection(self.Components, _vectors.Get(arguments, 1).Components))]);
        _vectors.AddMethod("WithinAABox", IsWithinBox);
    }

    private void InstallAngleMethods()
    {
        _angles.AddMethod("Forward", (self, _) => [_vectors.Create(AngleMath.ToBasis(self.Components).Forward)]);
        _angles.AddMethod("Right", (self, _) => [_vectors.Create(-AngleMath.ToBasis(self.Components).Left)]);
        _angles.AddMethod("Up", (self, _) => [_vectors.Create(AngleMath.ToBasis(self.Components).Up)]);
        _angles.AddMutator("Normalize", (self, _) => AngleMath.Normalize(self.Components));
        _angles.AddMutator("RotateAroundAxis", (self, arguments) => AngleMath.RotateAroundAxis(
            self.Components,
            _vectors.Get(arguments, 1).Components,
            arguments.GetNumber(2)));
    }

    /// <summary>Converts a position and angles between the map and the space given by the last two arguments.</summary>
    private ScriptValue[] Convert(HostCallArguments arguments, Func<Transform, Transform, Transform> convert)
    {
        var value = new Transform(GetVector(arguments, 0), GetAngle(arguments, 1));
        var result = convert(new Transform(GetVector(arguments, 2), GetAngle(arguments, 3)), value);
        return [CreateVector(result.Position), CreateAngle(result.Angles)];
    }

    private void AddMeasure(string name, Func<Vector3, float> measure) =>
        _vectors.AddMethod(name, (self, _) => [ScriptValue.FromNumber(measure(self.Components))]);

    private void AddMeasure(string name, Func<Vector3, Vector3, float> measure) => _vectors.AddMethod(
        name,
        (self, arguments) =>
            [ScriptValue.FromNumber(measure(self.Components, _vectors.Get(arguments, 1).Components))]);

    private ScriptValue[] GetNormalized(VectorValue self, HostCallArguments arguments) =>
        [_vectors.Create(AngleMath.NormalizeOrZero(self.Components))];

    private ScriptValue[] IsWithinBox(VectorValue self, HostCallArguments arguments)
    {
        var first = _vectors.Get(arguments, 1).Components;
        var second = _vectors.Get(arguments, 2).Components;
        var clamped = Vector3.Clamp(self.Components, Vector3.Min(first, second), Vector3.Max(first, second));
        return [ScriptValue.FromBoolean(clamped == self.Components)];
    }

    private ScriptValue[] LerpVector(HostCallArguments arguments) =>
    [
        _vectors.Create(Vector3.Lerp(
            _vectors.Get(arguments, 1).Components,
            _vectors.Get(arguments, 2).Components,
            (float)arguments.GetNumber(0))),
    ];

    private ScriptValue[] LerpAngle(HostCallArguments arguments) =>
    [
        _angles.Create(AngleMath.Lerp(
            (float)arguments.GetNumber(0),
            _angles.Get(arguments, 1).Components,
            _angles.Get(arguments, 2).Components)),
    ];

    private static Vector2 Flatten(Vector3 vector) => new(vector.X, vector.Y);
}
