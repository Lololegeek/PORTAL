using System.Numerics;
using Portal.GMod.Entities.Model;
using Portal.GMod.Types;
using Portal.GMod.Types.Angles;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods about the position, the angles and the parent of an entity.</summary>
internal sealed class TransformMethods(EntityTypes types, GeometryLibrary geometry) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        AddVector("GetPos", entity => entity.Body.Position);
        AddVector("GetLocalPos", entity => entity.LocalTransform.Position);
        AddVector("EyePos", entity => entity.EyePosition);
        AddVector("GetForward", entity => AngleMath.ToBasis(entity.Body.Angles).Forward);
        AddVector("GetRight", entity => -AngleMath.ToBasis(entity.Body.Angles).Left);
        AddVector("GetUp", entity => AngleMath.ToBasis(entity.Body.Angles).Up);
        AddAngle("GetAngles", entity => entity.Body.Angles);
        AddAngle("GetLocalAngles", entity => entity.LocalTransform.Angles);
        AddAngle("EyeAngles", entity => entity is GamePlayer player ? player.EyeAngles : entity.Body.Angles);

        AddMove(context, "SetPos", (entity, arguments) =>
            entity.MoveTo(entity.WorldTransform with { Position = geometry.GetVector(arguments, 1) }));
        AddMove(context, "SetAngles", (entity, arguments) =>
            entity.MoveTo(entity.WorldTransform with { Angles = geometry.GetAngle(arguments, 1) }));
        AddMove(context, "SetLocalPos", (entity, arguments) =>
            entity.MoveToLocal(entity.LocalTransform with { Position = geometry.GetVector(arguments, 1) }));
        AddMove(context, "SetLocalAngles", (entity, arguments) =>
            entity.MoveToLocal(entity.LocalTransform with { Angles = geometry.GetAngle(arguments, 1) }));

        InstallConversions();
        InstallHierarchy(context);
    }

    private void InstallConversions()
    {
        AddConversion("LocalToWorld", geometry.GetVector, (space, position) =>
            geometry.CreateVector(space.ToWorld(new Transform(position, Vector3.Zero)).Position));
        AddConversion("WorldToLocal", geometry.GetVector, (space, position) =>
            geometry.CreateVector(space.ToLocal(new Transform(position, Vector3.Zero)).Position));
        AddConversion("LocalToWorldAngles", geometry.GetAngle, (space, angles) =>
            geometry.CreateAngle(space.ToWorld(new Transform(Vector3.Zero, angles)).Angles));
        AddConversion("WorldToLocalAngles", geometry.GetAngle, (space, angles) =>
            geometry.CreateAngle(space.ToLocal(new Transform(Vector3.Zero, angles)).Angles));
    }

    private void InstallHierarchy(ILuaExecutionContext context)
    {
        types.AddMethod("GetParent", (entity, _) => [types.ToValue(entity.Parent)]);
        types.AddMethod("GetChildren", (entity, _) => [types.ToList(entity.Children)]);
        types.AddMethod("SetParent", (entity, arguments) =>
        {
            var parent = EntityTypes.GetOptional(arguments, 1);

            // Nothing moves with the map, and the map moves with nothing.
            if (entity.IsWorld || parent is { IsWorld: true })
            {
                return [];
            }

            context.Charge(entity.GetDescendants().Count);
            return entity.TrySetParent(parent)
                ? []
                : throw new LuaExecutionException(
                    LuaErrorKind.Runtime,
                    "an entity cannot be attached to itself or to an entity attached to it");
        });
    }

    private void AddVector(string name, Func<GameEntity, Vector3> get) =>
        types.AddMethod(name, (entity, _) => [geometry.CreateVector(get(entity))]);

    private void AddAngle(string name, Func<GameEntity, Vector3> get) =>
        types.AddMethod(name, (entity, _) => [geometry.CreateAngle(get(entity))]);

    private void AddMove(ILuaExecutionContext context, string name, Action<GameEntity, HostCallArguments> move) =>
        types.AddMethod(name, (entity, arguments) =>
        {
            context.Charge(entity.GetDescendants().Count);
            move(entity, arguments);
            return [];
        });

    private void AddConversion(
        string name,
        Func<HostCallArguments, int, Vector3> read,
        Func<Transform, Vector3, ScriptValue> convert) =>
        types.AddMethod(name, (entity, arguments) => [convert(entity.WorldTransform, read(arguments, 1))]);
}
