using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>
/// Provides the methods that set entities on fire. The simulated world keeps how long an entity burns; the flames,
/// their damage and the ignition of the entities around need a game engine.
/// </summary>
internal sealed class FireMethods(EntityTypes types, TimerScheduler scheduler) : ILuaLibrary
{
    public void Install(ILuaExecutionContext context)
    {
        types.AddMethod("IsOnFire", (entity, _) => [ScriptValue.FromBoolean(scheduler.CurrentTime < entity.BurnsUntil)]);
        types.AddServerMethod("Ignite", (entity, arguments) =>
        {
            var seconds = arguments.GetNumber(1);
            if (double.IsFinite(seconds) && seconds > 0)
            {
                entity.BurnsUntil = scheduler.CurrentTime + TimeSpan.FromSeconds(Math.Min(seconds, TimeSpan.MaxValue.TotalSeconds / 2));
            }

            return [];
        });
        types.AddServerMethod("Extinguish", (entity, _) =>
        {
            entity.BurnsUntil = TimeSpan.Zero;
            return [];
        });
    }
}
