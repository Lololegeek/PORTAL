using System.Numerics;

namespace Portal.GMod.Types.Triplets;

/// <summary>A mutable value of three single precision components, like Garry's Mod vectors and angles.</summary>
public abstract class Triplet
{
    /// <summary>The components, in declaration order.</summary>
    public Vector3 Components { get; set; }
}
