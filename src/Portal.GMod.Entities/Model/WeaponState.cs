namespace Portal.GMod.Entities.Model;

/// <summary>What a weapon keeps besides the state of every entity.</summary>
internal sealed class WeaponState
{
    /// <summary>How the holder carries the weapon, such as <c>pistol</c>.</summary>
    public string HoldType { get; set; } = string.Empty;

    /// <summary>The virtual time, in seconds, before which the primary attack cannot be used.</summary>
    public double NextPrimaryFire { get; set; }

    /// <summary>The virtual time, in seconds, before which the secondary attack cannot be used.</summary>
    public double NextSecondaryFire { get; set; }
}
