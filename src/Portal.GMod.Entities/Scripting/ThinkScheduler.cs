using Portal.GMod.Entities.Model;
using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Scripting;

/// <summary>Calls the <c>Think</c> function of scripted entities as the virtual time passes.</summary>
internal sealed class ThinkScheduler(EngineEvents events, TimerScheduler scheduler, ScriptRealm realm)
{
    /// <summary>The documented delay on the server, in seconds. Clients think every frame.</summary>
    private readonly double _defaultDelay = realm == ScriptRealm.Server ? 0.2 : 0;

    /// <summary>Makes an entity think on the next tick, and from then on.</summary>
    public void Start(GameEntity entity) => Schedule(entity, 0);

    /// <summary>Chooses when an entity thinks next.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="time">The virtual time, in seconds.</param>
    public void SetNextTime(GameEntity entity, double time)
    {
        // While thinking, only the value returned by the function tells whether to use this time.
        entity.Thinking.NextTime = time;
        if (!entity.Thinking.IsRunning && entity is { HasSpawned: true, ScriptedKind: ScriptedKind.Entity })
        {
            Schedule(entity, GetDelay(time));
        }
    }

    private void Schedule(GameEntity entity, double delay)
    {
        // A later call replaces this one.
        var ticket = ++entity.Thinking.Ticket;
        scheduler.CreateSimple(delay, () =>
        {
            if (!entity.IsRemoved && entity.Thinking.Ticket == ticket)
            {
                Think(entity);
            }

            return true;
        });
    }

    private void Think(GameEntity entity)
    {
        if (events.FindMethod(entity.Value, "Think") is not { } function)
        {
            return;
        }

        var state = entity.Thinking;
        state.NextTime = null;
        state.IsRunning = true;
        var keepsTime = events.Invoke(function, null, entity.Value).IsTruthy;
        state.IsRunning = false;
        Schedule(entity, keepsTime && state.NextTime is { } time ? GetDelay(time) : _defaultDelay);
    }

    private double GetDelay(double time) => time - scheduler.CurrentTime.TotalSeconds;
}
