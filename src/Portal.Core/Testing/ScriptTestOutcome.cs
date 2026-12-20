using Portal.Runtime.Abstractions;

namespace Portal.Core.Testing;

/// <summary>The outcome of one test script.</summary>
/// <param name="Script">The path relative to the test directory, using forward slashes.</param>
/// <param name="Passed">Whether the test passed.</param>
/// <param name="Failure">Why the test failed, or <see langword="null"/>.</param>
/// <param name="Result">The execution result.</param>
public sealed record ScriptTestOutcome(string Script, bool Passed, string? Failure, LuaExecutionResult Result);
