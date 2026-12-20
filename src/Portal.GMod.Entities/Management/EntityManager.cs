using Portal.GMod.Entities.Libraries;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Scripting;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Hooks;
using Portal.GMod.Timers;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Management;

/// <summary>Creates, finds and removes entities.</summary>
public sealed class EntityManager
{
    private const string WorldClass = "worldspawn";

    /// <summary>The engine restarts its counter after this number.</summary>
    private const int MaxCreationId = 10_000_000;

    private readonly IWorld _world;
    private readonly TimerScheduler _scheduler;
    private readonly EntityRegistry _registry;
    private readonly EntityTypes _types;
    private readonly EngineEvents _events;
    private readonly ScriptedEntities _scripts;
    private readonly bool _isServer;
    private int _nextCreationId;

    internal EntityManager(
        IWorld world,
        TimerScheduler scheduler,
        EntityTypes types,
        EngineEvents events,
        ScriptedEntities scripts,
        ScriptRealm realm)
    {
        _world = world;
        _scheduler = scheduler;
        _types = types;
        _events = events;
        _scripts = scripts;
        _isServer = realm == ScriptRealm.Server;
        _registry = new EntityRegistry(world.MaxPlayers);
    }

    /// <summary>The number of entities, including the map and the players.</summary>
    public int Count => _registry.Count;

    /// <summary>The entities, ordered by index.</summary>
    public IReadOnlyList<GameEntity> All => [.. _registry.Enumerate()];

    /// <summary>The players, ordered by index.</summary>
    internal IReadOnlyList<GamePlayer> Players => [.. _registry.EnumeratePlayers()];

    /// <summary>Finds an entity.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The entity, or <see langword="null"/>.</returns>
    public GameEntity? Find(int index) => _registry.Find(index);

    /// <summary>Creates an entity. Call it while the runtime executes.</summary>
    /// <param name="className">The entity class.</param>
    /// <returns>The entity, or <see langword="null"/> if the class is unknown or there are too many entities.</returns>
    public GameEntity? Create(string className)
    {
        ArgumentException.ThrowIfNullOrEmpty(className);
        if (className is WorldClass or GamePlayer.PlayerClass)
        {
            return null;
        }

        var definition = _scripts.FindClass(className);
        if (_registry.FindFreeIndex(isPlayer: false) is not { } index)
        {
            return null;
        }

        var body = definition is null ? _world.CreateBody(className) : _world.CreateScriptedBody(className);
        return body is null
            ? null
            : Add(new GameEntity(index, TakeCreationId(), _scheduler.CurrentTime, className, body), definition);
    }

    /// <summary>
    /// Removes an entity on the next tick, as Garry's Mod does. The map and the players cannot be removed this way.
    /// </summary>
    /// <param name="entity">The entity.</param>
    public void Remove(GameEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (!entity.IsWorld && entity is not GamePlayer)
        {
            ScheduleRemoval(entity);
        }
    }

    /// <summary>Finds a place for a player, or <see langword="null"/> if the server is full.</summary>
    internal int? FindFreePlayerIndex() => _registry.FindFreeIndex(isPlayer: true);

    /// <summary>Adds the body of a player to the world.</summary>
    internal GamePlayer CreatePlayer(int index, int userId, PlayerProfile profile)
    {
        var body = CreateRequiredBody(GamePlayer.PlayerClass);
        return Add(new GamePlayer(index, TakeCreationId(), _scheduler.CurrentTime, body, userId, profile));
    }

    /// <summary>Removes any entity on the next tick.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="beforeRemoval">What to do just before, if anything.</param>
    internal void ScheduleRemoval(GameEntity entity, Action? beforeRemoval = null)
    {
        if (entity.IsRemoved || entity.IsMarkedForDeletion)
        {
            return;
        }

        entity.Flags |= EntityFlags.KillMe;
        _scheduler.CreateSimple(0, () =>
        {
            // The entity may have been removed along with its parent.
            if (!entity.IsRemoved)
            {
                beforeRemoval?.Invoke();
                RemoveTree(entity);
            }

            return true;
        });
    }

    /// <summary>Forgets the callbacks added by a script.</summary>
    internal void RemoveCallbacksOwnedBy(ILuaScript script)
    {
        foreach (var entity in _registry.Enumerate())
        {
            entity.RemovalCallbacks.RemoveAll(callback => ReferenceEquals(callback.Owner, script));
        }
    }

    /// <summary>Starts over with an empty map.</summary>
    internal void Reset()
    {
        foreach (var entity in _registry.Enumerate())
        {
            entity.Body.Destroy();
            entity.Reference.Clear();
        }

        _registry.Clear();
        _nextCreationId = 0;

        var map = new GameEntity(0, TakeCreationId(), TimeSpan.Zero, WorldClass, CreateRequiredBody(WorldClass));
        _types.Bind(map);
        _registry.Add(map);
    }

    private T Add<T>(T entity, ScriptedClass? definition = null)
        where T : GameEntity
    {
        var isWeapon = definition?.Kind == ScriptedKind.Weapon || EntityKind.IsWeapon(entity.ClassName);
        entity.IsWeaponObject = isWeapon;
        _types.Bind(entity, isWeapon);
        _registry.Add(entity);
        if (definition is not null)
        {
            ScriptedEntities.Attach(entity, definition);
        }

        // The wiki documents this difference between the two sides.
        if (_isServer)
        {
            _scripts.SetUpDataTables(entity);
        }

        _events.Fire("OnEntityCreated", entity.Value);
        if (!_isServer)
        {
            _scripts.SetUpDataTables(entity);
        }

        return entity;
    }

    /// <summary>Removes an entity and those attached to it, except players.</summary>
    internal void RemoveTree(GameEntity root)
    {
        foreach (var entity in root.GetDescendants().Where(entity => entity is not GamePlayer).Prepend(root))
        {
            // A callback may have done it already.
            if (!entity.IsRemoved)
            {
                RemoveNow(entity);
            }
        }
    }

    private void RemoveNow(GameEntity entity)
    {
        entity.Flags |= EntityFlags.KillMe;
        _events.Fire("EntityRemoved", entity.Value, ScriptValue.FromBoolean(false));
        foreach (var callback in entity.RemovalCallbacks.ToArray())
        {
            _events.Invoke(callback.Function, callback.Owner, [entity.Value, .. callback.Arguments]);
        }

        _scripts.Call(entity, "OnRemove", ScriptValue.FromBoolean(false));
        entity.TrySetParent(null);
        foreach (var child in entity.Children.ToArray())
        {
            child.TrySetParent(null);
        }

        _registry.Remove(entity);
        entity.Reference.Clear();
        entity.Body.Destroy();
        foreach (var other in entity.DeletedWithThis.Where(other => !other.IsRemoved && other is not GamePlayer).ToArray())
        {
            RemoveTree(other);
        }
    }

    private IEntityBody CreateRequiredBody(string className) => _world.CreateBody(className)
        ?? throw new InvalidOperationException($"The world cannot create the body of '{className}'.");

    private int TakeCreationId()
    {
        var id = _nextCreationId;
        _nextCreationId = (id + 1) % MaxCreationId;
        return id;
    }
}
