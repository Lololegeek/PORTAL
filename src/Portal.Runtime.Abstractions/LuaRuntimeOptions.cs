namespace Portal.Runtime.Abstractions;

/// <summary>Configures a runtime.</summary>
public sealed record LuaRuntimeOptions
{
    /// <summary>The limits applied to each execution.</summary>
    public LuaExecutionLimits Limits { get; init; } = LuaExecutionLimits.Default;

    /// <summary>Translates sources before compilation, or <see langword="null"/> for the engine's own dialect.</summary>
    public ILuaSourceTransformer? SourceTransformer { get; init; }

    /// <summary>The libraries to install. Their instances must not be shared with another runtime.</summary>
    public IReadOnlyList<ILuaLibrary> Libraries { get; init; } = [];
}
