using System.Globalization;
using Portal.GMod.Entities.Model;
using Portal.GMod.Entities.Worlds;
using Portal.GMod.Hooks;
using Portal.Runtime.Abstractions;

namespace Portal.GMod.Entities.Management;

/// <summary>Connects players to the server and runs the hooks of their life. Call it while the runtime executes.</summary>
public sealed class PlayerManager
{
    /// <summary>The team of a player that has not chosen one, <c>TEAM_UNASSIGNED</c>.</summary>
    private const int UnassignedTeam = 1001;

    private const int MaxUserId = 32766;
    private const int DefaultHealth = 100;
    private const string DefaultModel = "models/player.mdl";
    private const string ViewModelClass = "predicted_viewmodel";

    private readonly IWorld _world;
    private readonly EntityManager _entities;
    private readonly EngineEvents _events;
    private readonly bool _isServer;
    private int _lastUserId;
    private uint _nextBotAccount;

    internal PlayerManager(IWorld world, EntityManager entities, EngineEvents events, ScriptRealm realm)
    {
        _world = world;
        _entities = entities;
        _events = events;
        _isServer = realm == ScriptRealm.Server;
    }

    /// <summary>The connected players, ordered by index.</summary>
    public IReadOnlyList<GamePlayer> All => _entities.Players;

    /// <summary>The player who uses this client. A server has none.</summary>
    public GamePlayer? Local { get; set; }

    /// <summary>Connects a player and spawns it.</summary>
    /// <param name="profile">Who the player is.</param>
    /// <returns>The player, or <see langword="null"/> if the server is full.</returns>
    public GamePlayer? Connect(PlayerProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (All.Count == _world.MaxPlayers)
        {
            return null;
        }

        Fire(
            "PlayerConnect",
            ScriptValue.FromText(profile.Name),
            ScriptValue.FromText(profile.IsBot ? "none" : profile.Address));

        // A hook may have connected a bot in the last slot.
        if (_entities.FindFreePlayerIndex() is not { } index)
        {
            return null;
        }

        var player = Create(index, TakeUserId(), profile);
        if (!profile.IsBot)
        {
            Fire(
                "PlayerAuthed",
                player.Value,
                ScriptValue.FromText(profile.SteamId.ToString()),
                ScriptValue.FromText(LegacyUniqueId.Compute(player, _world).ToString(CultureInfo.InvariantCulture)));
        }

        Fire("PlayerInitialSpawn", player.Value, ScriptValue.FromBoolean(false));
        Spawn(player);
        return player;
    }

    /// <summary>Adds a player of the server to a client, with the same numbers.</summary>
    /// <param name="index">The index of the entity.</param>
    /// <param name="userId">The number of the connection.</param>
    /// <param name="profile">Who the player is.</param>
    /// <exception cref="InvalidOperationException">Another entity has this index.</exception>
    public GamePlayer AddCopy(int index, int userId, PlayerProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, _world.MaxPlayers);
        if (_entities.Find(index) is not null)
        {
            throw new InvalidOperationException($"There is already a player at index {index}.");
        }

        var player = Create(index, userId, profile);
        player.IsAlive = true;
        player.Health = DefaultHealth;
        player.MaxHealth = DefaultHealth;
        return player;
    }

    /// <summary>Removes at once a player who left the server.</summary>
    /// <param name="player">The player added with <see cref="AddCopy"/>.</param>
    public void RemoveCopy(GamePlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!player.IsRemoved)
        {
            _entities.RemoveTree(player);
        }
    }

    /// <summary>Connects a player controlled by the server. A single player game has no room for one.</summary>
    /// <param name="name">The displayed name.</param>
    /// <returns>The player, or <see langword="null"/> if the server is full.</returns>
    public GamePlayer? ConnectBot(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return _world.MaxPlayers == 1
            ? null
            : Connect(new PlayerProfile(name, new SteamId(_nextBotAccount++)) { IsBot = true });
    }

    /// <summary>Disconnects a player on the next tick.</summary>
    /// <param name="player">The player.</param>
    public void Disconnect(GamePlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        _entities.ScheduleRemoval(player, () =>
        {
            Fire("PlayerDisconnected", player.Value);
            foreach (var viewModel in player.ViewModels.OfType<GameEntity>().Where(entity => !entity.IsRemoved))
            {
                _entities.RemoveTree(viewModel);
            }
        });
    }

    /// <summary>Spawns a player, or spawns it again.</summary>
    /// <param name="player">The player.</param>
    public void Spawn(GamePlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.IsAlive = true;
        player.Health = DefaultHealth;
        player.MaxHealth = DefaultHealth;
        player.Armor = 0;
        player.Body.Spawn();
        CreateViewModels(player);
        MoveToSpawnPoint(player);
        Fire("PlayerSpawn", player.Value, ScriptValue.FromBoolean(false));
    }

    /// <summary>Kills a player, who then counts as its own killer.</summary>
    /// <param name="player">The player.</param>
    /// <param name="isSilent">Whether to run <c>PlayerSilentDeath</c> instead of <c>PlayerDeath</c>.</param>
    public void Kill(GamePlayer player, bool isSilent)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!player.IsAlive)
        {
            return;
        }

        if (isSilent)
        {
            // The player is still alive during this hook.
            Fire("PlayerSilentDeath", player.Value);
        }

        player.IsAlive = false;
        player.Health = 0;
        if (!isSilent)
        {
            Fire("PlayerDeath", player.Value, player.Value, player.Value);
        }

        Fire("PostPlayerDeath", player.Value);
    }

    internal void Reset()
    {
        _lastUserId = 0;
        _nextBotAccount = 0;
        Local = null;
    }

    private GamePlayer Create(int index, int userId, PlayerProfile profile)
    {
        var player = _entities.CreatePlayer(index, userId, profile);
        player.Body.Model = DefaultModel;
        player.Team = UnassignedTeam;

        // MOVETYPE_WALK.
        player.RenderState.MoveType = 2;
        return player;
    }

    /// <summary>Gives the player the view models that the wiki documents, once.</summary>
    private void CreateViewModels(GamePlayer player)
    {
        if (!_isServer)
        {
            return;
        }

        for (var i = 0; i < player.ViewModels.Length; i++)
        {
            if (player.ViewModels[i] is { IsRemoved: false })
            {
                continue;
            }

            player.ViewModels[i] = _entities.Create(ViewModelClass);
            if (player.ViewModels[i] is { } viewModel)
            {
                viewModel.Owner = player;
            }
        }
    }

    /// <summary>Places the player where the gamemode chooses, facing the same way as the spawn point.</summary>
    private void MoveToSpawnPoint(GamePlayer player)
    {
        if (!_isServer
            || EntityLibrary.FindEntity(_events.Fire("PlayerSelectSpawn", player.Value, ScriptValue.FromBoolean(false)))
                is not { } spot)
        {
            return;
        }

        var place = spot.WorldTransform;
        player.EyeAngles = place.Angles;
        player.MoveTo(place with { Angles = new System.Numerics.Vector3(0, place.Angles.Y, 0) });
    }

    /// <summary>Runs one of the hooks that only exist on the server.</summary>
    private void Fire(string eventName, params ScriptValue[] arguments)
    {
        if (_isServer)
        {
            _events.Fire(eventName, arguments);
        }
    }

    private int TakeUserId()
    {
        do
        {
            _lastUserId = _lastUserId == MaxUserId ? 0 : _lastUserId + 1;
        }
        while (All.Any(player => player.UserId == _lastUserId));

        return _lastUserId;
    }
}
