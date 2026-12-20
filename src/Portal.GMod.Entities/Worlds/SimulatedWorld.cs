namespace Portal.GMod.Entities.Worlds;

/// <summary>
/// A world without a game: bodies remember their properties, and nothing moves by itself. It cannot know which
/// classes exist, so it accepts all of them.
/// </summary>
public sealed class SimulatedWorld : IWorld
{
    /// <inheritdoc />
    public string MapName { get; init; } = "gm_construct";

    /// <inheritdoc />
    public int MaxPlayers { get; init; } = 16;

    /// <inheritdoc />
    public bool IsDedicated => true;

    /// <inheritdoc />
    public bool IsMounted(string game) => false;

    /// <inheritdoc />
    public IEntityBody CreateBody(string className) => new SimulatedBody();

    /// <inheritdoc />
    public IEntityBody CreateScriptedBody(string className) => new SimulatedBody();

    /// <inheritdoc />
    public bool TryShowMessage(IEntityBody player, MessageDestination destination, string text) => false;
}
