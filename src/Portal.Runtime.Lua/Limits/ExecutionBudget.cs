using System.Diagnostics;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua.Limits;

/// <summary>Tracks what one execution consumed. Once exceeded, it stays exceeded.</summary>
internal sealed class ExecutionBudget(LuaExecutionLimits limits)
{
    private readonly long _startTimestamp = Stopwatch.GetTimestamp();

    // The engine runs synchronously on the calling thread, so the per-thread counter covers the whole execution.
    private readonly long _startAllocatedBytes = GC.GetAllocatedBytesForCurrentThread();

    public long InstructionsCharged { get; private set; }

    public string? Violation { get; private set; }

    public void Charge(long instructions)
    {
        InstructionsCharged += instructions;
        Check();
    }

    public void Check()
    {
        Violation ??= FindViolation();
        if (Violation is not null)
        {
            throw new ExecutionLimitException(Violation);
        }
    }

    public void Exceed(string violation)
    {
        Violation ??= violation;
        Check();
    }

    private string? FindViolation()
    {
        if (InstructionsCharged >= limits.MaxInstructions)
        {
            return $"instruction limit of {limits.MaxInstructions} exceeded";
        }

        if (Stopwatch.GetElapsedTime(_startTimestamp) > limits.MaxDuration)
        {
            return FormattableString.Invariant($"time limit of {limits.MaxDuration.TotalSeconds} s exceeded");
        }

        return GC.GetAllocatedBytesForCurrentThread() - _startAllocatedBytes > limits.MaxAllocatedBytes
            ? $"allocation limit of {limits.MaxAllocatedBytes} bytes exceeded"
            : null;
    }
}
