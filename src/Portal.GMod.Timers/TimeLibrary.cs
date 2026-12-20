using System.Diagnostics;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Timers;

/// <summary>Provides <c>CurTime</c>, <c>RealTime</c>, <c>FrameTime</c> and <c>SysTime</c>.</summary>
/// <param name="scheduler">The scheduler that owns the virtual clock.</param>
public sealed class TimeLibrary(TimerScheduler scheduler) : ILuaLibrary
{
    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var start = Stopwatch.GetTimestamp();

        context.Register("CurTime", _ => [ScriptValue.FromNumber(scheduler.CurrentTime.TotalSeconds)]);
        context.Register("RealTime", _ => [ScriptValue.FromNumber(scheduler.CurrentTime.TotalSeconds)]);
        context.Register("FrameTime", _ => [ScriptValue.FromNumber(scheduler.TickInterval.TotalSeconds)]);
        context.Register("SysTime", _ => [ScriptValue.FromNumber(Stopwatch.GetElapsedTime(start).TotalSeconds)]);
    }
}
