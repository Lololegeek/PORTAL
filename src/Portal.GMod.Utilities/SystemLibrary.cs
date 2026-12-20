using Portal.Runtime.Abstractions;

namespace Portal.GMod.Utilities;

/// <summary>Provides the part of the <c>system</c> library that describes the computer that runs the server.</summary>
public sealed class SystemLibrary : ILuaLibrary
{
    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Register("system.IsWindows", _ => [ScriptValue.FromBoolean(OperatingSystem.IsWindows())]);
        context.Register("system.IsLinux", _ => [ScriptValue.FromBoolean(OperatingSystem.IsLinux())]);
        context.Register("system.IsOSX", _ => [ScriptValue.FromBoolean(OperatingSystem.IsMacOS())]);
    }
}
