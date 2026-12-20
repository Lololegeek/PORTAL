using System.Numerics;

namespace Portal.GMod.Types.Angles;

/// <summary>The axes of an orientation.</summary>
/// <param name="Forward">The direction looked at.</param>
/// <param name="Left">The direction to the left.</param>
/// <param name="Up">The direction above.</param>
public readonly record struct Basis(Vector3 Forward, Vector3 Left, Vector3 Up);
