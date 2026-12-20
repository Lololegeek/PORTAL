using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Files.Mounts;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Scripts;

/// <summary>
/// Runs scripts with the Garry's Mod compatibility layer in the current process. It has no hard guarantees:
/// use <see cref="SandboxProcessExecutor"/> for untrusted scripts.
/// </summary>
/// <param name="runtimeFactory">Creates the runtime of each script.</param>
public sealed class InProcessScriptExecutor(ILuaRuntimeFactory runtimeFactory) : IScriptExecutor
{
    /// <inheritdoc />
    public Task<LuaExecutionResult> ExecuteAsync(ScriptRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Execute(request));
    }

    private LuaExecutionResult Execute(ScriptRequest request)
    {
        var environment = new GModEnvironment(new GModEnvironmentOptions
        {
            Realm = request.Realm,
            AllowSimulation = true,
            ModuleResolver = request.IncludeRoot is { } root ? new DirectoryModuleResolver(root) : null,
            LuaFiles = request.IncludeRoot is { } lua ? new DirectoryFileMount(lua, ".lua") : new EmptyFileMount(),
            DataFiles = request.DataDirectory is { } data ? new WritableDirectoryMount(data) : new MemoryFileMount(),
        });
        using var runtime = runtimeFactory.Create(environment.CreateRuntimeOptions(request.Limits));

        var result = runtime.Run(request.Name, request.Source);
        if (result.Status != LuaExecutionStatus.Completed || request.AdvanceSeconds <= 0)
        {
            return result;
        }

        return Merge(result, runtime.Execute(() => environment.Timers.Advance(request.AdvanceSeconds)));
    }

    private static LuaExecutionResult Merge(LuaExecutionResult script, LuaExecutionResult timers) => timers with
    {
        Output = [.. script.Output, .. timers.Output],
        NonFatalErrors = [.. script.NonFatalErrors, .. timers.NonFatalErrors],
        ReturnValues = script.ReturnValues,
        Duration = script.Duration + timers.Duration,
        InstructionsCharged = script.InstructionsCharged + timers.InstructionsCharged,
    };
}
