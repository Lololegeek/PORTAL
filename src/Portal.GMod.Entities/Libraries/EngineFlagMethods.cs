using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods about the engine flags (<c>EFL_*</c>). Scripts can set them; the engine sets none of its own,
/// except <c>EFL_KILLME</c> on entities marked for deletion.
/// </summary>
internal sealed class EngineFlagMethods(EntityTypes types) : ILuaLibrary
{
    /// <summary><c>EFL_KILLME</c>, which only removal can set.</summary>
    private const int KillMe = 1;

    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("GetEFlags", (entity, _) => [ScriptValue.FromNumber(Get(entity))]);
        types.AddMethod("IsEFlagSet", (entity, arguments) =>
            [ScriptValue.FromBoolean((Get(entity) & GetFlags(arguments)) != 0)]);
        types.AddMethod("AddEFlags", (entity, arguments) =>
        {
            entity.EngineFlags |= GetFlags(arguments) & ~KillMe;
            return [];
        });
        types.AddMethod("RemoveEFlags", (entity, arguments) =>
        {
            entity.EngineFlags &= ~GetFlags(arguments);
            return [];
        });
    }

    private static int Get(Model.GameEntity entity) => entity.EngineFlags | (entity.IsMarkedForDeletion ? KillMe : 0);

    private static int GetFlags(HostCallArguments arguments) => EngineInteger.From(arguments.GetNumber(1));
}
