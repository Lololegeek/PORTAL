namespace Portal.GMod.API.Catalog;

/// <summary>How far the implementation of a Garry's Mod API has progressed.</summary>
public enum ApiStatus
{
    /// <summary>Calling the API raises an explicit compatibility error.</summary>
    NotStarted,

    /// <summary>Work has begun, but the API is not usable.</summary>
    InDevelopment,

    /// <summary>The API works with the documented differences.</summary>
    Partial,

    /// <summary>The API is implemented, without dedicated tests.</summary>
    Implemented,

    /// <summary>The API is implemented and covered by automated tests.</summary>
    Tested,

    /// <summary>The behaviour was compared with a real Garry's Mod server.</summary>
    ReferenceCompatible,
}
