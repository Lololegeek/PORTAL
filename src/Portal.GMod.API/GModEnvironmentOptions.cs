using Portal.GMod.Entities.Worlds;
using Portal.GMod.Files.Mounts;
using Portal.GMod.Gamemodes;
using Portal.GMod.Networking;
using Portal.GMod.Networking.Transport;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.API;

/// <summary>Configures the Garry's Mod compatibility layer of one runtime.</summary>
public sealed record GModEnvironmentOptions
{
    /// <summary>The side scripts run on. It sets the <c>SERVER</c> and <c>CLIENT</c> globals.</summary>
    public ScriptRealm Realm { get; init; } = ScriptRealm.Server;

    /// <summary>The server tick interval. Garry's Mod defaults to about 66 ticks per second.</summary>
    public TimeSpan TickInterval { get; init; } = TimeSpan.FromMilliseconds(15);

    /// <summary>Whether scripts may call <c>timer.Advance</c>, which does not exist in Garry's Mod.</summary>
    public bool AllowSimulation { get; init; }

    /// <summary>Finds the files requested by <c>include</c>. Without it, every <c>include</c> fails.</summary>
    public ILuaModuleResolver? ModuleResolver { get; init; }

    /// <summary>The game behind the entities. By default, it is simulated.</summary>
    public IWorld World { get; init; } = new SimulatedWorld();

    /// <summary>Carries the messages of the <c>net</c> library. By default, they are lost.</summary>
    public INetworkTransport NetworkTransport { get; init; } = new DisconnectedTransport();

    /// <summary>The names of the messages. Give a client the same object as its server.</summary>
    public NetworkStringTable NetworkStrings { get; init; } = new();

    /// <summary>The files scripts can read with the <c>LUA</c> search path. There are none by default.</summary>
    public IFileMount LuaFiles { get; init; } = new EmptyFileMount();

    /// <summary>The data directory of the <c>file</c> library. By default, it is empty and stays in memory.</summary>
    public IWritableFileMount DataFiles { get; init; } = new MemoryFileMount();

    /// <summary>The gamemodes that <c>engine.GetGamemodes</c> lists.</summary>
    public IReadOnlyList<GamemodeInfo> InstalledGamemodes { get; init; } = [];
}
