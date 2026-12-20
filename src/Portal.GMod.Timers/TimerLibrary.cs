using Portal.Runtime.Abstractions;

namespace Portal.GMod.Timers;

/// <summary>Provides the <c>timer</c> library.</summary>
/// <param name="scheduler">The scheduler that runs the timers.</param>
/// <param name="allowSimulation">
/// Whether to expose <c>timer.Advance</c>, a PORTAL extension that moves the virtual clock from Lua.
/// </param>
public sealed class TimerLibrary(TimerScheduler scheduler, bool allowSimulation) : ILuaLibrary
{
    private const long InstructionsPerExecution = 20;

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        scheduler.Clear();

        context.Register("timer.Create", arguments => Create(context, arguments));
        context.Register("timer.Simple", arguments => CreateSimple(context, arguments));
        context.Register("timer.Adjust", arguments => Adjust(context, arguments));
        context.Register("timer.Remove", Remove);
        context.Register("timer.Destroy", Remove);
        context.Register("timer.Exists", arguments =>
            [ScriptValue.FromBoolean(scheduler.TryGet(arguments.GetString(0), out _))]);
        context.Register("timer.Start", arguments => Control(arguments, scheduler.Start));
        context.Register("timer.Stop", arguments => Control(arguments, scheduler.Stop));
        context.Register("timer.Pause", arguments => Control(arguments, scheduler.Pause));
        context.Register("timer.UnPause", arguments => Control(arguments, scheduler.Resume));
        context.Register("timer.Toggle", arguments => Control(arguments, Toggle));
        context.Register("timer.RepsLeft", GetRepetitionsLeft);
        context.Register("timer.TimeLeft", GetTimeLeft);

        if (allowSimulation)
        {
            context.Register("timer.Advance", Advance);
        }
    }

    /// <inheritdoc />
    public void OnScriptUnloaded(ILuaScript script) => scheduler.RemoveOwnedBy(script);

    private ScriptValue[] Create(ILuaExecutionContext context, HostCallArguments arguments)
    {
        scheduler.Create(
            arguments.GetString(0),
            GetDelay(arguments, 1),
            ToRepetitions(arguments.GetNumber(2)),
            Wrap(context, arguments.GetFunction(3)),
            context.CurrentScript);
        return [];
    }

    private ScriptValue[] CreateSimple(ILuaExecutionContext context, HostCallArguments arguments)
    {
        scheduler.CreateSimple(
            GetDelay(arguments, 0),
            Wrap(context, arguments.GetFunction(1)),
            context.CurrentScript);
        return [];
    }

    private ScriptValue[] Adjust(ILuaExecutionContext context, HostCallArguments arguments)
    {
        var name = arguments.GetString(0);
        var delay = GetDelay(arguments, 1);
        var repetitions = arguments.GetOptionalNumber(2);
        var callback = arguments.GetOptionalFunction(3);
        if (!scheduler.TryGet(name, out var timer))
        {
            return [ScriptValue.FromBoolean(false)];
        }

        scheduler.Adjust(
            timer,
            delay,
            repetitions is { } count ? ToRepetitions(count) : null,
            callback is null ? null : Wrap(context, callback));
        return [ScriptValue.FromBoolean(true)];
    }

    private ScriptValue[] Remove(HostCallArguments arguments)
    {
        scheduler.Remove(arguments.GetString(0));
        return [];
    }

    private ScriptValue[] Control(HostCallArguments arguments, Func<TimerEntry, bool> operation) =>
        [ScriptValue.FromBoolean(scheduler.TryGet(arguments.GetString(0), out var timer) && operation(timer))];

    private bool Toggle(TimerEntry timer) =>
        timer.State == TimerState.Paused ? scheduler.Resume(timer) : scheduler.Pause(timer);

    private ScriptValue[] GetRepetitionsLeft(HostCallArguments arguments) =>
        scheduler.TryGet(arguments.GetString(0), out var timer)
            ? [ScriptValue.FromNumber(timer.RepetitionsLeft)]
            : [ScriptValue.Nil];

    private ScriptValue[] GetTimeLeft(HostCallArguments arguments)
    {
        if (!scheduler.TryGet(arguments.GetString(0), out var timer))
        {
            return [ScriptValue.Nil];
        }

        // Garry's Mod reports the time left on a paused timer as a negative number.
        var seconds = scheduler.GetTimeLeft(timer).TotalSeconds;
        return [ScriptValue.FromNumber(timer.State == TimerState.Running ? seconds : -seconds)];
    }

    private ScriptValue[] Advance(HostCallArguments arguments)
    {
        var seconds = arguments.GetNumber(0);
        if (scheduler.IsAdvancing)
        {
            throw new LuaExecutionException(
                LuaErrorKind.Runtime,
                "timer.Advance cannot be called from a timer callback");
        }

        try
        {
            scheduler.Advance(seconds);
        }
        catch (ArgumentOutOfRangeException)
        {
            throw arguments.BadArgument(0, "finite, non-negative number");
        }

        return [];
    }

    /// <summary>A failing callback is reported and removes its timer, but does not stop the others.</summary>
    private static Func<bool> Wrap(ILuaExecutionContext context, ILuaFunction callback)
    {
        var owner = context.CurrentScript;
        return () =>
        {
            // An empty callback executes almost nothing in Lua, so account for the host's work as well.
            context.Charge(InstructionsPerExecution);
            try
            {
                context.RunAs(owner, () => callback.Invoke());
                return true;
            }
            catch (LuaExecutionException exception)
            {
                context.ReportError(exception.Error);
                return false;
            }
        };
    }

    private static double GetDelay(HostCallArguments arguments, int index)
    {
        var delay = arguments.GetNumber(index);
        return double.IsNaN(delay) ? throw arguments.BadArgument(index, "number other than NaN") : delay;
    }

    private static int ToRepetitions(double value) =>
        double.IsNaN(value) ? 0 : (int)Math.Clamp(value, 0, int.MaxValue);
}
