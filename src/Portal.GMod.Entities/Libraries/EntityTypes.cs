using Portal.GMod.Entities.Model;
using Portal.GMod.Types.MetaTables;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Libraries;

/// <summary>Exposes entities to Lua as the <c>Entity</c>, <c>Player</c> and <c>Weapon</c> types.</summary>
internal sealed class EntityTypes(MetaTableRegistry registry, ScriptRealm realm)
{
    private const string EntityName = "Entity";
    private const string PlayerName = "Player";
    private const string WeaponName = "Weapon";

    /// <summary>Garry's Mod gives every kind of entity the same number.</summary>
    private const int TypeId = 9;

    private static readonly ScriptValue _ownerField = ScriptValue.FromText("Owner");

    private ILuaExecutionContext? _context;
    private ILuaTable? _entityTable;
    private ILuaTable? _playerTable;
    private ILuaTable? _weaponTable;

    /// <summary>The <c>NULL</c> entity.</summary>
    public ScriptValue Null { get; private set; }

    public static bool IsEntity(ScriptValue value) => value.TryGetHostObject<EntityReference>(out _);

    public void Install(ILuaExecutionContext context)
    {
        _context = context;
        _entityTable = context.CreateTable();
        _playerTable = context.CreateTable();
        _weaponTable = context.CreateTable();
        registry.AddHostType(EntityName, TypeId, _entityTable);
        registry.AddHostType(PlayerName, TypeId, _playerTable);
        registry.AddHostType(WeaponName, TypeId, _weaponTable);
        _playerTable[ScriptValue.FromText("MetaBaseClass")] = ScriptValue.FromTable(_entityTable);
        _weaponTable[ScriptValue.FromText("MetaBaseClass")] = ScriptValue.FromTable(_entityTable);

        AddFunction(_entityTable, "__index", arguments => [GetEntityMember(arguments)]);
        AddFunction(_playerTable, "__index", arguments => [GetPlayerMember(arguments)]);
        AddFunction(_weaponTable, "__index", arguments => [GetWeaponMember(arguments)]);
        AddSharedMetamethod("__newindex", SetMember);
        AddSharedMetamethod("__tostring", arguments => [ScriptValue.FromText(Describe(GetOptional(arguments, 0)))]);
        AddSharedMetamethod("__eq", arguments => [ScriptValue.FromBoolean(AreEqual(arguments[0], arguments[1]))]);

        Null = context.CreateUserData(new EntityReference(null), _entityTable);
        context.SetGlobal("NULL", Null);
    }

    /// <summary>Gives an entity the object and the table that scripts use.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="isWeapon">Whether the entity is a weapon, which has the methods of weapons.</param>
    public void Bind(GameEntity entity, bool isWeapon = false) => entity.Bind(
        _context!.CreateUserData(
            entity.Reference,
            entity is GamePlayer ? _playerTable! : isWeapon ? _weaponTable! : _entityTable!),
        _context.CreateTable());

    /// <summary>Gets the Lua value of an entity, or <c>NULL</c>.</summary>
    public ScriptValue ToValue(GameEntity? entity) => entity is { IsRemoved: false } ? entity.Value : Null;

    /// <summary>Creates the Lua list of some entities.</summary>
    public ScriptValue ToList(IEnumerable<GameEntity> entities)
    {
        var list = _context!.CreateTable();
        var count = 0;
        foreach (var entity in entities)
        {
            list[ScriptValue.FromNumber(++count)] = entity.Value;
        }

        _context.Charge(count);
        return ScriptValue.FromTable(list);
    }

    /// <summary>Gets an entity argument that cannot be <c>NULL</c>.</summary>
    public static GameEntity Get(HostCallArguments arguments, int index)
    {
        if (!arguments[index].TryGetHostObject<EntityReference>(out var reference))
        {
            throw arguments.BadArgument(index, EntityName);
        }

        return reference.Target
            ?? throw new LuaExecutionException(LuaErrorKind.Runtime, "Tried to use a NULL entity!");
    }

    /// <summary>Gets an entity argument that can be <c>NULL</c> or <c>nil</c>.</summary>
    public static GameEntity? GetOptional(HostCallArguments arguments, int index)
    {
        if (arguments[index].TryGetHostObject<EntityReference>(out var reference))
        {
            return reference.Target;
        }

        return arguments[index].IsNil ? null : throw arguments.BadArgument(index, EntityName);
    }

    /// <summary>Adds a method to every entity. Its first argument is the entity.</summary>
    public void AddMethod(string name, Func<GameEntity, HostCallArguments, ScriptValue[]> method) =>
        AddFunction(_entityTable!, name, arguments => method(Get(arguments, 0), arguments));

    /// <summary>Adds a method that accepts <c>NULL</c>, which becomes <see langword="null"/>.</summary>
    public void AddNullableMethod(string name, Func<GameEntity?, ScriptValue> method) =>
        AddFunction(_entityTable!, name, arguments => IsEntity(arguments[0])
            ? [method(GetOptional(arguments, 0))]
            : throw arguments.BadArgument(0, EntityName));

    /// <summary>Adds a method that only exists on the server.</summary>
    public void AddServerMethod(string name, Func<GameEntity, HostCallArguments, ScriptValue[]> method)
    {
        if (realm == ScriptRealm.Server)
        {
            AddMethod(name, method);
        }
    }

    /// <summary>Adds a method to players. Its first argument is the player.</summary>
    public void AddPlayerMethod(string name, Func<GamePlayer, HostCallArguments, ScriptValue[]> method) =>
        AddFunction(_playerTable!, name, arguments => method(
            Get(arguments, 0) as GamePlayer ?? throw arguments.BadArgument(0, PlayerName),
            arguments));

    /// <summary>Adds a method to players that only exists on the server.</summary>
    public void AddServerPlayerMethod(string name, Func<GamePlayer, HostCallArguments, ScriptValue[]> method)
    {
        if (realm == ScriptRealm.Server)
        {
            AddPlayerMethod(name, method);
        }
    }

    /// <summary>Adds a method to weapons. Its first argument is the weapon.</summary>
    public void AddWeaponMethod(string name, Func<GameEntity, HostCallArguments, ScriptValue[]> method) =>
        AddFunction(_weaponTable!, name, arguments => method(Get(arguments, 0), arguments));

    private static string Describe(GameEntity? entity) => entity switch
    {
        null => "[NULL Entity]",
        GamePlayer player => $"Player [{player.Index}][{player.Profile.Name}]",
        { IsWeaponObject: true } => $"Weapon [{entity.Index}][{entity.ClassName}]",
        _ => $"Entity [{entity.Index}][{entity.ClassName}]",
    };

    private static bool AreEqual(ScriptValue left, ScriptValue right) =>
        left.TryGetHostObject<EntityReference>(out var first)
        && right.TryGetHostObject<EntityReference>(out var second)
        && first.Target == second.Target;

    private static ScriptValue GetFirst(ScriptValue key, params ILuaTable?[] tables)
    {
        if (!key.IsNil)
        {
            foreach (var table in tables)
            {
                if (table?[key] is { IsNil: false } value)
                {
                    return value;
                }
            }
        }

        return ScriptValue.Nil;
    }

    /// <summary>Looks in the type, then in the entity. <c>Owner</c> is an old name of <c>GetOwner()</c>.</summary>
    private ScriptValue GetEntityMember(HostCallArguments arguments)
    {
        var key = arguments[1];
        var entity = GetOptional(arguments, 0);
        var value = GetFirst(key, _entityTable, entity?.Fields);
        return value.IsNil && entity is not null && key == _ownerField ? ToValue(entity.Owner) : value;
    }

    private ScriptValue GetPlayerMember(HostCallArguments arguments) =>
        GetFirst(arguments[1], _playerTable, _entityTable, GetOptional(arguments, 0)?.Fields);

    private ScriptValue GetWeaponMember(HostCallArguments arguments)
    {
        var key = arguments[1];
        var entity = GetOptional(arguments, 0);
        var value = GetFirst(key, _weaponTable, _entityTable, entity?.Fields);
        return value.IsNil && entity is not null && key == _ownerField ? ToValue(entity.Owner) : value;
    }

    /// <summary>Garry's Mod ignores what scripts store on <c>NULL</c>.</summary>
    private ScriptValue[] SetMember(HostCallArguments arguments)
    {
        if (GetOptional(arguments, 0) is { } entity)
        {
            if (arguments[1].IsNil)
            {
                throw arguments.BadArgument(1, "key");
            }

            entity.Fields[arguments[1]] = arguments[2];
        }

        return [];
    }

    /// <summary>Lua only compares two objects when their metatables share the same function.</summary>
    private void AddSharedMetamethod(string name, HostFunction function)
    {
        var value = ScriptValue.FromFunction(_context!.CreateFunction(name, function));
        _entityTable![ScriptValue.FromText(name)] = value;
        _playerTable![ScriptValue.FromText(name)] = value;
        _weaponTable![ScriptValue.FromText(name)] = value;
    }

    private void AddFunction(ILuaTable table, string name, HostFunction function) =>
        table[ScriptValue.FromText(name)] = ScriptValue.FromFunction(_context!.CreateFunction(name, function));
}
