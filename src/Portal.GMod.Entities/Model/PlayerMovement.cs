using System.Numerics;

namespace Portal.GMod.Entities.Model;

/// <summary>
/// How fast a player moves. The game applies these values; a simulated world only keeps them. The initial values are
/// not compared with Garry's Mod, as player classes usually set them.
/// </summary>
public sealed class PlayerMovement
{
    /// <summary>The speed when walking, in units per second.</summary>
    public double WalkSpeed { get; set; } = 200;

    /// <summary>The speed when running.</summary>
    public double RunSpeed { get; set; } = 400;

    /// <summary>The speed when walking slowly.</summary>
    public double SlowWalkSpeed { get; set; } = 100;

    /// <summary>The fraction of the walking speed kept when crouching.</summary>
    public double CrouchedWalkSpeed { get; set; } = 0.3;

    /// <summary>The time to crouch, in seconds.</summary>
    public double DuckSpeed { get; set; } = 0.3;

    /// <summary>The time to stand up, in seconds.</summary>
    public double UnDuckSpeed { get; set; } = 0.3;

    /// <summary>The strength of a jump.</summary>
    public double JumpPower { get; set; } = 200;

    /// <summary>The gravity scale of the player. 1 is the default.</summary>
    public double Gravity { get; set; } = 1;

    /// <summary>The speed on ladders.</summary>
    public double LadderClimbSpeed { get; set; } = 200;

    /// <summary>The speed that the player cannot exceed.</summary>
    public double MaxSpeed { get; set; } = 400;

    /// <summary>Whether other players push this one away.</summary>
    public bool AvoidsPlayers { get; set; } = true;

    /// <summary>Whether the player goes through the players of its team.</summary>
    public bool IgnoresTeammates { get; set; }

    /// <summary>Whether the player can use the flashlight.</summary>
    public bool CanUseFlashlight { get; set; } = true;

    /// <summary>Whether the player drops the active weapon on death.</summary>
    public bool DropsWeaponOnDeath { get; set; }

    /// <summary>The lowest corner of the box of a standing player, relative to its position.</summary>
    public Vector3 HullMin { get; set; } = DefaultHullMin;

    /// <summary>The highest corner of the box of a standing player.</summary>
    public Vector3 HullMax { get; set; } = DefaultHullMax;

    /// <summary>The lowest corner of the box of a crouching player.</summary>
    public Vector3 DuckHullMin { get; set; } = DefaultHullMin;

    /// <summary>The highest corner of the box of a crouching player.</summary>
    public Vector3 DuckHullMax { get; set; } = DefaultDuckHullMax;

    /// <summary>The boxes of the Source SDK, which Garry's Mod keeps.</summary>
    internal static Vector3 DefaultHullMin { get; } = new(-16, -16, 0);

    internal static Vector3 DefaultHullMax { get; } = new(16, 16, 72);

    internal static Vector3 DefaultDuckHullMax { get; } = new(16, 16, 36);

    /// <summary>Gives back the default boxes.</summary>
    public void ResetHull()
    {
        HullMin = DefaultHullMin;
        HullMax = DefaultHullMax;
        DuckHullMin = DefaultHullMin;
        DuckHullMax = DefaultDuckHullMax;
    }
}
