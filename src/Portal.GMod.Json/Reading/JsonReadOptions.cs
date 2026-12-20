namespace Portal.GMod.Json.Reading;

/// <summary>The optional arguments of <c>util.JSONToTable</c>.</summary>
/// <param name="IgnoreLimits">Whether to read any number of keys.</param>
/// <param name="IgnoreConversions">Whether to keep every key as a string.</param>
internal sealed record JsonReadOptions(bool IgnoreLimits, bool IgnoreConversions);
