using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods that set engine state kept by <see cref="EntityRenderState"/>, and <c>DeleteOnRemove</c>.
/// The initial move type was not compared with Garry's Mod, except for players, who walk.
/// </summary>
internal sealed class EngineStateMethods(EntityTypes types) : ILuaLibrary
{
    /// <summary><c>FSOLID_NOT_SOLID</c>.</summary>
    private const int NotSolid = 4;

    public void Install(ILuaExecutionContext context)
    {
        // The simulated world has no water and plays no sound effects: the values are read or accepted, not kept.
        types.AddMethod("WaterLevel", (_, _) => [ScriptValue.FromNumber(0)]);
        types.AddMethod("SetDSP", (_, _) => []);
        AddFlags("Effects", "IsEffectActive", state => state.Effects, (state, value) => state.Effects = value);
        AddFlags("SolidFlags", null, state => state.SolidFlags, (state, value) => state.SolidFlags = value);
        types.AddMethod("SetSolidFlags", (entity, arguments) =>
        {
            entity.RenderState.SolidFlags = GetNumber(arguments);
            return [];
        });
        types.AddMethod("SetNotSolid", (entity, arguments) =>
        {
            var state = entity.RenderState;
            state.SolidFlags = arguments[1].IsTruthy ? state.SolidFlags | NotSolid : state.SolidFlags & ~NotSolid;
            return [];
        });

        types.AddMethod("DrawShadow", (entity, arguments) =>
        {
            entity.RenderState.DrawsShadow = arguments[1].IsTruthy;
            return [];
        });
        types.AddServerMethod("SetTransmitWithParent", (entity, arguments) =>
        {
            entity.RenderState.TransmitsWithParent = arguments[1].IsTruthy;
            return [];
        });
        types.AddMethod("GetMoveType", (entity, _) => [ScriptValue.FromNumber(entity.RenderState.MoveType)]);
        types.AddMethod("SetMoveType", (entity, arguments) =>
        {
            entity.RenderState.MoveType = GetNumber(arguments);
            return [];
        });

        types.AddServerMethod("DeleteOnRemove", (entity, arguments) =>
        {
            var other = EntityTypes.Get(arguments, 1);
            if (other != entity && !entity.DeletedWithThis.Contains(other))
            {
                entity.DeletedWithThis.Add(other);
            }

            return [];
        });
        types.AddServerMethod("DontDeleteOnRemove", (entity, arguments) =>
        {
            entity.DeletedWithThis.Remove(EntityTypes.Get(arguments, 1));
            return [];
        });
    }

    private static int GetNumber(HostCallArguments arguments) => EngineInteger.From(arguments.GetNumber(1));

    private void AddFlags(
        string name,
        string? testName,
        Func<EntityRenderState, int> get,
        Action<EntityRenderState, int> set)
    {
        types.AddMethod($"Get{name}", (entity, _) => [ScriptValue.FromNumber(get(entity.RenderState))]);
        types.AddMethod($"Add{name}", (entity, arguments) =>
        {
            set(entity.RenderState, get(entity.RenderState) | GetNumber(arguments));
            return [];
        });
        types.AddMethod($"Remove{name}", (entity, arguments) =>
        {
            set(entity.RenderState, get(entity.RenderState) & ~GetNumber(arguments));
            return [];
        });
        if (testName is not null)
        {
            types.AddMethod(testName, (entity, arguments) =>
            {
                var flags = GetNumber(arguments);
                return [ScriptValue.FromBoolean((get(entity.RenderState) & flags) == flags)];
            });
        }
    }
}
