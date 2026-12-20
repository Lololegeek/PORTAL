namespace Portal.GMod.Entities.Effects;

/// <summary>An effect that a script dispatched with <c>util.Effect</c>.</summary>
/// <param name="Name">The name of the effect.</param>
/// <param name="Data">The values of the effect when it was dispatched.</param>
public sealed record DispatchedEffect(string Name, EffectData Data);
