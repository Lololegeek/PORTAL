using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Worlds;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Provides the part of the <c>game</c> library that describes the server.</summary>
internal sealed class GameFunctions(EntityTypes types, EntityManager entities, IWorld world) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        context.Register("game.GetMap", _ => [ScriptValue.FromText(world.MapName)]);
        context.Register("game.GetWorld", _ => [types.ToValue(entities.Find(0))]);
        context.Register("game.MaxPlayers", _ => [ScriptValue.FromNumber(world.MaxPlayers)]);
        context.Register("game.SinglePlayer", _ => [ScriptValue.FromBoolean(world.MaxPlayers == 1)]);
        context.Register("game.AddParticles", arguments =>
        {
            // Nothing is loaded without a game engine.
            arguments.GetString(0);
            return [];
        });
        context.Register("IsMounted", arguments =>
            [ScriptValue.FromBoolean(world.IsMounted(LuaText.Decode(arguments.GetString(0))))]);
        context.Register("game.IsDedicated", _ => [ScriptValue.FromBoolean(world.IsDedicated)]);
    }
}
