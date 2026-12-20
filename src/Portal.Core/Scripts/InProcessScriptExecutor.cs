using Portal.Core.Servers;
using Portal.GMod.API;
using Portal.GMod.API.Modules;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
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
        var files = CreateLuaMount(request);
        var environment = new GModEnvironment(new GModEnvironmentOptions
        {
            Realm = request.Realm,
            AllowSimulation = true,
            World = CreateWorld(request.Players.Count),
            ModuleResolver = new MountModuleResolver(files),
            LuaFiles = files,
            DataFiles = request.DataDirectory is { } data ? new WritableDirectoryMount(data) : new MemoryFileMount(),
        });
        using var runtime = runtimeFactory.Create(environment.CreateRuntimeOptions(request.Limits));

        var result = request.Server is { } server
            ? runtime.Execute(() => environment.Game.Start(server.Gamemode))
            : null;
        if (result is null or { Status: LuaExecutionStatus.Completed })
        {
            var script = runtime.Run(request.Name, request.Source);
            result = result is null ? script : Merge(result, script);
        }

        for (var i = 0; i < request.Players.Count && result.Status == LuaExecutionStatus.Completed; i++)
        {
            var profile = new PlayerProfile(request.Players[i], new SteamId((uint)i + 1));
            result = Merge(result, runtime.Execute(() => environment.Players.Connect(profile)));
        }

        return result.Status == LuaExecutionStatus.Completed && request.AdvanceSeconds > 0
            ? Merge(result, runtime.Execute(() => environment.Timers.Advance(request.AdvanceSeconds)))
            : result;
    }

    private static IFileMount CreateLuaMount(ScriptRequest request) => request switch
    {
        { Server: { } server } => ServerDirectory.CreateLuaMount(server.Directory),
        { IncludeRoot: { } root } => new DirectoryFileMount(root, ".lua"),
        _ => new EmptyFileMount(),
    };

    /// <summary>Creates a world with enough slots for the players.</summary>
    private static SimulatedWorld CreateWorld(int playerCount)
    {
        var world = new SimulatedWorld();
        return playerCount > world.MaxPlayers ? new SimulatedWorld { MaxPlayers = playerCount } : world;
    }

    private static LuaExecutionResult Merge(LuaExecutionResult previous, LuaExecutionResult next) => next with
    {
        Output = [.. previous.Output, .. next.Output],
        NonFatalErrors = [.. previous.NonFatalErrors, .. next.NonFatalErrors],
        ReturnValues = previous.ReturnValues,
        Duration = previous.Duration + next.Duration,
        InstructionsCharged = previous.InstructionsCharged + next.InstructionsCharged,
    };
}
