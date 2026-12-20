using Portal.GMod.Entities.Effects;
using Portal.GMod.Entities.Libraries;
using Portal.GMod.Entities.Management;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Networking;
using Portal.GMod.Entities.Scripting;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Hooks;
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
        "entities/entity.lua",
        "entities/datatable.lua",
        "entities/player.lua",
        "entities/lookup.lua",
        "entities/team.lua",
        "classes/registry.lua",
        "classes/bases.lua",
    ];

    private readonly EffectDataType _effects;
    private readonly EntityTypes _types;
    private readonly EngineEvents _events = new();
    private readonly NetworkVariables _globals = new();
    private readonly NetworkVariables _globals2 = new();
    private readonly IReadOnlyList<ILuaLibrary> _parts;
    private readonly MapLoader _map;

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
        var thinking = new ThinkScheduler(_events, scheduler, realm);
        var scripts = new ScriptedEntities(_events, thinking);
        Entities = new EntityManager(world, scheduler, _types, _events, scripts, realm);
        Players = new PlayerManager(world, Entities, _events, realm);
        var keyValues = new KeyValueWriter(_events, scripts);
        _map = new MapLoader(Entities, keyValues, scripts);
        var networkTypes = new NetworkTypes(geometry, _types);
        _effects = new EffectDataType(registry, geometry, _types);
        _parts =
        [
            new IdentityMethods(_types),
            new TransformMethods(_types, geometry),
            new AppearanceMethods(_types),
            new StateMethods(_types, keyValues),
            new LifetimeMethods(_types, Entities, Players, scripts),
            new ScriptedMethods(_types, scripts, thinking),
            new DataTableMethods(_types, networkTypes),
            new NetworkVariableMethods(_types, networkTypes, _events),
            new GlobalVariableFunctions(networkTypes, _globals, _globals2),
            new PlayerIdentityMethods(_types, world, scheduler),
            new PlayerStateMethods(_types, geometry),
            new PlayerActionMethods(_types, Players, world),
            new PlayerMovementMethods(_types),
            new PlayerRoleMethods(_types),
            new PlayerWeaponMethods(_types, Entities, scripts, _events),
            new PlayerAmmoMethods(_types),
            new PlayerInfoMethods(_types, realm),
            new MapMethods(_types, Entities),
            new EngineFlagMethods(_types),
            new PlayerHullMethods(_types, geometry),
            new PlayerColorMethods(_types, geometry),
            new WeaponMethods(_types, scripts),
            new EngineStateMethods(_types),
            new PlayerVehicleMethods(_types),
            new FireMethods(_types, scheduler),
            new WorldBoundsFunctions(_types, Entities, geometry, realm),
            new EntityFunctions(_types, Entities, geometry, realm),
            new PlayerFunctions(_types, Players, realm),
            new GameFunctions(_types, Entities, world),
            new SteamIdFunctions(),
            _effects,
        ];
    }

    /// <summary>The entities.</summary>
    public EntityManager Entities { get; }

    /// <summary>The players.</summary>
    public PlayerManager Players { get; }

    /// <summary>The effects that scripts dispatched with <c>util.Effect</c>, oldest first. Nothing draws them.</summary>
    public IReadOnlyList<DispatchedEffect> DispatchedEffects => _effects.Dispatched;

    /// <summary>
    /// Creates the entities of the map, with their key values. Call it once, while the runtime executes, before
    /// <c>InitPostEntity</c>.
    /// </summary>
    /// <param name="map">The entities, in the order of the map file.</param>
    public void LoadMap(IReadOnlyList<MapEntity> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        _map.Load(map);
    }

    /// <summary>Gets the player that a Lua value represents.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The player, or <see langword="null"/> if the value is something else or the player left.</returns>
    public static GamePlayer? FindPlayer(ScriptValue value) =>
        value.TryGetHostObject<EntityReference>(out var reference) ? reference.Target as GamePlayer : null;

    /// <summary>Gets the entity that a Lua value represents.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The entity, or <see langword="null"/> if the value is something else or the entity was removed.</returns>
    public static GameEntity? FindEntity(ScriptValue value) =>
        value.TryGetHostObject<EntityReference>(out var reference) ? reference.Target : null;

    /// <summary>Gets the Lua value of an entity, or <c>NULL</c> without one. The library must be installed.</summary>
    /// <param name="entity">The entity.</param>
    public ScriptValue GetValue(GameEntity? entity) => _types.ToValue(entity);

    /// <summary>Adds a method to players. Call it after the library is installed.</summary>
    /// <param name="name">The name of the method.</param>
    /// <param name="method">The implementation. Its first argument in Lua is the player.</param>
    public void AddPlayerMethod(string name, Func<GamePlayer, HostCallArguments, ScriptValue[]> method) =>
        _types.AddPlayerMethod(name, method);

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
