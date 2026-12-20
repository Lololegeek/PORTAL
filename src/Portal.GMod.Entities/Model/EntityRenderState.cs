namespace Portal.GMod.Entities.Model;

/// <summary>
/// The engine state that scripts set and read back: drawing effects, solidity flags, shadows, networking and
/// movement. The simulated world keeps it; a game engine applies it.
/// </summary>
public sealed class EntityRenderState
{
    /// <summary>The <c>EF_*</c> flags.</summary>
    public int Effects { get; set; }

    /// <summary>The <c>FSOLID_*</c> flags.</summary>
    public int SolidFlags { get; set; }

    /// <summary>Whether the entity casts a shadow.</summary>
    public bool DrawsShadow { get; set; } = true;

    /// <summary>Whether the entity is sent to clients only with its parent.</summary>
    public bool TransmitsWithParent { get; set; }

    /// <summary>The <c>MOVETYPE_*</c> constant.</summary>
    public int MoveType { get; set; }
}
