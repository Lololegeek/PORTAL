namespace Portal.GMod.Entities.Model;

/// <summary>
/// What Lua code holds. Every reference to a removed entity becomes <c>NULL</c> at once, since each entity has
/// only one.
/// </summary>
/// <param name="target">The entity, or <see langword="null"/> for <c>NULL</c>.</param>
internal sealed class EntityReference(GameEntity? target)
{
    public GameEntity? Target { get; private set; } = target;

    public void Clear() => Target = null;
}
