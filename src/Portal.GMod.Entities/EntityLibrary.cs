using Portal.GMod.Entities.Libraries;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Networking;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Timers;
using Portal.GMod.Types;
using Portal.GMod.Types.MetaTables;
using Portal.GMod.Utilities;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities;

/// <summary>
/// Provides entities and players. Install it after the hooks, the timers, the geometry types and the script helpers.
/// </summary>
public sealed class EntityLibrary : ILuaLibrary
{
    /// <summary>The embedded scripts, in dependency order.</summary>
    private static readonly string[] _scripts =
    [
        "entities/constants.lua",
        "entities/entity.lua",
        "entities/player.lua",
        "entities/lookup.lua",
        "entities/team.lua",
    ];

    private readonly EntityTypes _types;
    private readonly EngineEvents _events = new();
    private readonly NetworkVariables _globals = new();
    private readonly NetworkVariables _globals2 = new();
    private readonly IReadOnlyList<ILuaLibrary> _parts;

    /// <summary>Creates the library.</summary>
    /// <param name="world">The game behind the entities.</param>
    /// <param name="scheduler">The scheduler that owns the virtual clock.</param>
    /// <param name="geometry">The vectors and angles.</param>
    /// <param name="registry">The registry that receives the types.</param>
    /// <param name="realm">The side scripts run on.</param>
    /// <exception cref="ArgumentOutOfRangeException">The world has an invalid number of player slots.</exception>
    public EntityLibrary(
        IWorld world,
        TimerScheduler scheduler,
        GeometryLibrary geometry,
        MetaTableRegistry registry,
        ScriptRealm realm)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentOutOfRangeException.ThrowIfLessThan(world.MaxPlayers, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(world.MaxPlayers, 128);

        _types = new EntityTypes(registry, realm);
        Entities = new EntityManager(world, scheduler, _types, _events);
        Players = new PlayerManager(world, Entities, _events, realm);
        var networkTypes = new NetworkTypes(geometry, _types);
        _parts =
        [
            new IdentityMethods(_types),
            new TransformMethods(_types, geometry),
            new AppearanceMethods(_types),
            new StateMethods(_types),
            new LifetimeMethods(_types, Entities, Players),
            new NetworkVariableMethods(_types, networkTypes, _events),
            new GlobalVariableFunctions(networkTypes, _globals, _globals2),
            new PlayerIdentityMethods(_types, world, scheduler),
            new PlayerStateMethods(_types, geometry),
            new PlayerActionMethods(_types, Players, world),
            new EntityFunctions(_types, Entities, geometry, realm),
            new PlayerFunctions(_types, Players, realm),
            new GameFunctions(_types, Entities, world),
            new SteamIdFunctions(),
        ];
    }

    /// <summary>The entities.</summary>
    public EntityManager Entities { get; }

    /// <summary>The players.</summary>
    public PlayerManager Players { get; }

    /// <inheritdoc />
    public void Install(ILuaExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _events.Install(context);
        _types.Install(context);
        _globals.Clear();
        _globals2.Clear();
        Players.Reset();
        Entities.Reset();
        foreach (var part in _parts)
        {
            part.Install(context);
        }

        EmbeddedScripts.Run(context, typeof(EntityLibrary).Assembly, _scripts);
    }

    /// <inheritdoc />
    public void OnScriptUnloaded(ILuaScript script) => Entities.RemoveCallbacksOwnedBy(script);
}
