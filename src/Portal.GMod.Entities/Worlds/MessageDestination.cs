namespace Portal.GMod.Entities.Worlds;

/// <summary>Where a message appears. The values are those of the <c>HUD_PRINT</c> constants.</summary>
public enum MessageDestination
{
    /// <summary>The console, formerly also the top of the screen.</summary>
    Notify = 1,

    /// <summary>The console.</summary>
    Console = 2,

    /// <summary>The chat.</summary>
    Talk = 3,

    /// <summary>The center of the screen.</summary>
    Center = 4,
}
