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

    /// <summary>The pitch, yaw and roll of the view.</summary>
    public Vector3 EyeAngles { get; set; }

    /// <inheritdoc />
    internal override Vector3 EyePosition => Body.Position + _viewOffset;
}
