namespace Portal.Runtime.Abstractions;

/// <summary>
/// Limits applied to each execution. They are checked between Lua instructions, so a single host call
/// can overshoot them. Use process isolation when a hard guarantee is needed.
/// </summary>
public sealed record LuaExecutionLimits
{
    /// <summary>The default limits.</summary>
    public static LuaExecutionLimits Default { get; } = new();

    /// <summary>The maximum number of Lua instructions.</summary>
    public long MaxInstructions { get; init; } = 50_000_000;

    /// <summary>The maximum wall-clock duration.</summary>
    public TimeSpan MaxDuration { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The maximum number of bytes allocated during the execution. This counts every allocation,
    /// including memory already collected.
    /// </summary>
    public long MaxAllocatedBytes { get; init; } = 1024L * 1024 * 1024;

    /// <summary>The maximum number of characters written to the output.</summary>
    public int MaxOutputCharacters { get; init; } = 1024 * 1024;

    /// <summary>The maximum length, in bytes, of a string built by <c>string.rep</c>.</summary>
    public int MaxRepeatedStringLength { get; init; } = 16 * 1024 * 1024;

    /// <summary>The maximum length, in characters, of a source file.</summary>
    public int MaxSourceLength { get; init; } = 8 * 1024 * 1024;

    /// <summary>The maximum depth of Lua calls nested through host functions.</summary>
    public int MaxHostCallDepth { get; init; } = 64;

    /// <summary>Checks that every limit is usable.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A limit is zero or negative.</exception>
    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxInstructions);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(MaxDuration, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxAllocatedBytes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxOutputCharacters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxRepeatedStringLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxSourceLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxHostCallDepth);
    }
}
