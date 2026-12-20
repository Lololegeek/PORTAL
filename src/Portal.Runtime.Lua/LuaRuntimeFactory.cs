using System.Reflection;
using Portal.Runtime.Abstractions;

namespace Portal.Runtime.Lua;

/// <summary>Creates runtimes backed by Lua-CSharp, a managed Lua 5.2 interpreter.</summary>
public sealed class LuaRuntimeFactory : ILuaRuntimeFactory
{
    /// <inheritdoc />
    public LuaEngineInfo Engine { get; } = new("Lua-CSharp", ReadEngineVersion(), "Lua 5.2");

    /// <inheritdoc />
    public ILuaRuntime Create(LuaRuntimeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Limits.Validate();
        return new LuaRuntime(options);
    }

    private static string ReadEngineVersion() => typeof(LuaRuntimeFactory).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "LuaEngineVersion")
        .Value ?? "unknown";
}
