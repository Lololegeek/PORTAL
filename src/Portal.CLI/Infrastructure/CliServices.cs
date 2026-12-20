using Portal.Core.Scripts;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Lua;
using Portal.Runtime.Sandbox;

namespace Portal.CLI.Infrastructure;

/// <summary>Creates the services used by the commands.</summary>
internal sealed class CliServices
{
    public ILuaRuntimeFactory RuntimeFactory { get; } = new LuaRuntimeFactory();

    public IScriptExecutor CreateInProcessExecutor() => new InProcessScriptExecutor(RuntimeFactory);

    public static IScriptExecutor CreateSandbox(long? maxHeapBytes = null)
    {
        var options = SandboxWorkerHost.CreateProcessOptions();
        return new SandboxProcessExecutor(
            maxHeapBytes is { } bytes ? options with { MaxHeapBytes = bytes } : options);
    }
}
