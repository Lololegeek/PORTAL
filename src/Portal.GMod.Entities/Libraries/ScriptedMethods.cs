using Portal.GMod.Entities.Scripting;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the methods that drive scripted entities.</summary>
internal sealed class ScriptedMethods(
    EntityTypes types,
    ScriptedEntities scripts,
    ThinkScheduler thinking) : ILuaLibrary
{
    /// <summary>The value of <c>USE_ON</c>, the default kind of use.</summary>
    private const int UseOn = 1;

    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("IsScripted", (entity, _) => [ScriptValue.FromBoolean(entity.IsScripted)]);
        types.AddMethod("NextThink", (entity, arguments) =>
        {
            var time = arguments.GetNumber(1);
            if (!double.IsFinite(time))
            {
                throw arguments.BadArgument(1, "finite number");
            }

            thinking.SetNextTime(entity, time);
            return [];
        });
        types.AddServerMethod("Use", (entity, arguments) =>
        {
            if (!entity.IsScripted)
            {
                throw new LuaExecutionException(
                    LuaErrorKind.UnsupportedApi,
                    $"PORTAL cannot use a '{entity.ClassName}': only scripted entities react (it needs a game engine adapter)");
            }

            scripts.Call(
                entity,
                "Use",
                types.ToValue(EntityTypes.GetOptional(arguments, 1)),
                types.ToValue(EntityTypes.GetOptional(arguments, 2)),
                ScriptValue.FromNumber(arguments.GetOptionalNumber(3) ?? UseOn),
                ScriptValue.FromNumber(arguments.GetOptionalNumber(4) ?? 0));
            return [];
        });
    }
}
