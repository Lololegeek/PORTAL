using System.Numerics;
using Portal.GMod.Entities.Networking;
using Portal.GMod.Entities.Scripting;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Types.Angles;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Model;

/// <summary>An entity, as scripts see it.</summary>
public class GameEntity
{
    private readonly List<GameEntity> _children = [];
    private GameEntity? _owner;
    private Transform _local;
    private WeaponState? _weapon;

    internal GameEntity(int index, int creationId, TimeSpan creationTime, string className, IEntityBody body)
    {
        Index = index;
        CreationId = creationId;
        CreationTime = creationTime;
        ClassName = className;
        Body = body;
        Reference = new EntityReference(this);
    }

    /// <summary>The slot of the entity. It can be reused after the removal of the entity.</summary>
    public int Index { get; }

    /// <summary>The number of entities created before this one.</summary>
    public int CreationId { get; }

    /// <summary>The virtual time of the creation.</summary>
    public TimeSpan CreationTime { get; }

    /// <summary>The entity class.</summary>
    public string ClassName { get; }

    /// <summary>What represents the entity in the game.</summary>
    public IEntityBody Body { get; }

    /// <summary>Whether this is the map itself.</summary>
    public bool IsWorld => Index == 0;

    /// <summary>Whether the class of the entity is written in Lua.</summary>
    public bool IsScripted => ScriptedKind != ScriptedKind.None;

    /// <summary>Whether the entity no longer exists.</summary>
    public bool IsRemoved => Reference.Target is null;

    /// <summary>Whether the entity will be removed on the next tick.</summary>
    public bool IsMarkedForDeletion => Flags.HasFlag(EntityFlags.KillMe);

    /// <summary>The order of the entity in the map file, or -1 if the map did not create it.</summary>
    public int MapCreationId { get; internal set; } = -1;

    /// <summary>The virtual time at which the fire set by <c>Ignite</c> goes out.</summary>
    public TimeSpan BurnsUntil { get; set; }

    /// <summary>The health.</summary>
    public int Health { get; set; }

    /// <summary>The health of an undamaged entity.</summary>
    public int MaxHealth { get; set; }

    /// <summary>The entity this one moves with, if any.</summary>
    public GameEntity? Parent { get; private set; }

    /// <summary>The entities that move with this one.</summary>
    public IReadOnlyList<GameEntity> Children => _children;

    /// <summary>The entity this one belongs to, if any.</summary>
    public GameEntity? Owner
    {
        get => _owner is { IsRemoved: false } ? _owner : null;
        set => _owner = value;
    }

    /// <summary>The object Lua code receives.</summary>
    public ScriptValue Value { get; private set; }

    /// <summary>The position and angles relative to the parent, or to the map without one.</summary>
    internal Transform LocalTransform => Parent is null ? WorldTransform : _local;

    /// <summary>The position and angles in the map.</summary>
    internal Transform WorldTransform => new(Body.Position, Body.Angles);

    /// <summary>The position of the eyes.</summary>
    internal virtual Vector3 EyePosition => Body.Position;

    internal ScriptedKind ScriptedKind { get; set; }

    /// <summary>Whether scripts see the entity as a <c>Weapon</c>.</summary>
    internal bool IsWeaponObject { get; set; }

    /// <summary>The state of a weapon, created on first use.</summary>
    internal WeaponState Weapon => _weapon ??= new WeaponState();

    /// <summary>Whether a scripted entity was initialized.</summary>
    internal bool HasSpawned { get; set; }

    internal ThinkState Thinking { get; } = new();

    internal EntityReference Reference { get; }

    internal EntityFlags Flags { get; set; }

    /// <summary>The engine flags (<c>EFL_*</c>) that scripts set.</summary>
    internal int EngineFlags { get; set; }

    /// <summary>The name that other entities of the map use to refer to this one, as a byte string.</summary>
    internal string TargetName { get; set; } = string.Empty;

    /// <summary>The values scripts store on the entity.</summary>
    internal ILuaTable Fields { get; private set; } = null!;

    internal Dictionary<string, ScriptValue> KeyValues { get; } = new(StringComparer.OrdinalIgnoreCase);

    internal List<RemovalCallback> RemovalCallbacks { get; } = [];

    /// <summary>The engine state that scripts set and read back.</summary>
    internal EntityRenderState RenderState { get; } = new();

    /// <summary>The entities removed with this one (<c>DeleteOnRemove</c>).</summary>
    internal List<GameEntity> DeletedWithThis { get; } = [];

    internal NetworkVariables NetworkVariables { get; } = new();

    internal NetworkVariables NetworkVariables2 { get; } = new();

    /// <summary>The variables that scripted entities declare, by type and slot.</summary>
    internal NetworkVariables DataTable { get; } = new();

    internal void Bind(ScriptValue value, ILuaTable fields)
    {
        Value = value;
        Fields = fields;
    }

    /// <summary>Moves the entity, and the entities attached to it.</summary>
    internal void MoveTo(Transform world)
    {
        Place(world);
        _local = Parent?.WorldTransform.ToLocal(world) ?? world;
        MoveDescendants();
    }

    /// <summary>Moves the entity relative to its parent.</summary>
    internal void MoveToLocal(Transform local)
    {
        Place(Parent?.WorldTransform.ToWorld(local) ?? local);
        _local = local;
        MoveDescendants();
    }

    /// <summary>Attaches the entity to another, without moving it.</summary>
    /// <returns>Whether the entity was attached. An entity cannot be attached to itself or its descendants.</returns>
    internal bool TrySetParent(GameEntity? parent)
    {
        for (var ancestor = parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            if (ancestor == this)
            {
                return false;
            }
        }

        Parent?._children.Remove(this);
        Parent = parent;
        parent?._children.Add(this);
        _local = parent?.WorldTransform.ToLocal(WorldTransform) ?? default;
        return true;
    }

    /// <summary>Lists the entities attached to this one, directly or not. Parents come before their children.</summary>
    internal IReadOnlyList<GameEntity> GetDescendants()
    {
        // A chain of entities can be long enough to exhaust the stack of a recursive method.
        List<GameEntity> descendants = [.. _children];
        for (var i = 0; i < descendants.Count; i++)
        {
            descendants.AddRange(descendants[i]._children);
        }

        return descendants;
    }

    private void MoveDescendants()
    {
        foreach (var entity in GetDescendants())
        {
            entity.Place(entity.Parent!.WorldTransform.ToWorld(entity._local));
        }
    }

    private void Place(Transform world)
    {
        Body.Position = world.Position;
        Body.Angles = world.Angles;
    }
}
