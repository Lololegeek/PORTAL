namespace Portal.Core.Diagnostics;

/// <summary>The result of one installation check.</summary>
/// <param name="Name">What was checked.</param>
/// <param name="Passed">Whether the check passed.</param>
/// <param name="Details">What was found.</param>
public sealed record DiagnosticCheck(string Name, bool Passed, string Details);
