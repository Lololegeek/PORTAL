using System.Numerics;
using Portal.GMod.Entities.Worlds;

namespace Portal.GMod.Entities.Model;

/// <summary>A player, as scripts see it.</summary>
public sealed class GamePlayer : GameEntity
{
    /// <summary>The class of every player.</summary>
    public const string PlayerClass = "player";

    /// <summary>The height of the eyes of a standing player.</summary>
    private static readonly Vector3 _viewOffset = new(0, 0, 64);

    private GameEntity? _observerTarget;
    private GameEntity? _hands;

    internal GamePlayer(
        int index,
        int creationId,
        TimeSpan creationTime,
        IEntityBody body,
        int userId,
        PlayerProfile profile)
        : base(index, creationId, creationTime, PlayerClass, body)
    {
        UserId = userId;
        Profile = profile;
        Flags = profile.IsBot ? EntityFlags.Client | EntityFlags.FakeClient : EntityFlags.Client;
    }

    /// <summary>The number of this connection, unique among the players of the server.</summary>
    public int UserId { get; }

    /// <summary>Who the player is.</summary>
    public PlayerProfile Profile { get; }

    /// <summary>Whether the player is alive.</summary>
    public bool IsAlive { get; internal set; }

    /// <summary>The team number.</summary>
    public int Team { get; set; }

    /// <summary>The number of kills.</summary>
    public int Frags { get; set; }

    /// <summary>The number of deaths.</summary>
    public int Deaths { get; set; }

    /// <summary>The armor.</summary>
    public int Armor { get; set; }

    /// <summary>The armor of an undamaged player.</summary>
    public int MaxArmor { get; set; } = 100;

    /// <summary>How fast the player moves.</summary>
    public PlayerMovement Movement { get; } = new();

    /// <summary>The weapons and the ammunition.</summary>
    public PlayerInventory Inventory { get; } = new();

    /// <summary>
    /// The console variables that the client shares with the server (<c>FCVAR_USERINFO</c>), by name. A host fills it.
    /// </summary>
    public Dictionary<string, string> UserInfo { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The player class chosen by <c>player_manager</c>, as a number.</summary>
    public int ClassId { get; set; }

    /// <summary>The <c>OBS_MODE_*</c> constant: 0 when the player plays.</summary>
    public int ObserverMode { get; set; }

    /// <summary>The entity the player watches.</summary>
    public GameEntity? ObserverTarget
    {
        get => _observerTarget is { IsRemoved: false } ? _observerTarget : null;
        set => _observerTarget = value;
    }

    /// <summary>The entity that shows the hands in first person.</summary>
    public GameEntity? Hands
    {
        get => _hands is { IsRemoved: false } ? _hands : null;
        set => _hands = value;
    }

    /// <summary>The entities that show the weapon in first person. The server creates three at the first spawn.</summary>
    internal GameEntity?[] ViewModels { get; } = new GameEntity?[3];

    /// <summary>The color of the player model, with components from 0 to 1.</summary>
    public Vector3 PlayerColor { get; set; } = Vector3.One;

    /// <summary>The color of the weapons, with components from 0 to 1.</summary>
    public Vector3 WeaponColor { get; set; } = Vector3.One;

    /// <summary>Whether other players see the weapon in the hands of the player.</summary>
    public bool DrawsWorldModel { get; set; } = true;

    /// <summary>Whether the player sees the weapon in first person.</summary>
    public bool DrawsViewModel { get; set; } = true;

    /// <summary>Whether the crosshair is shown.</summary>
    public bool IsCrosshairEnabled { get; set; } = true;

    /// <summary>The pitch, yaw and roll of the view.</summary>
    public Vector3 EyeAngles { get; set; }

    /// <inheritdoc />
    internal override Vector3 EyePosition => Body.Position + _viewOffset;
}
