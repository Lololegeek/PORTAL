namespace Portal.GMod.Entities.Scripting;

/// <summary>Where the class of an entity comes from.</summary>
internal enum ScriptedKind
{
    /// <summary>The game defines the class.</summary>
    None,

    /// <summary>The class was registered with <c>scripted_ents.Register</c>.</summary>
    Entity,

    /// <summary>The class was registered with <c>weapons.Register</c>.</summary>
    Weapon,
}
