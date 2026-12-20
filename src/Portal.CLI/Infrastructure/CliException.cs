namespace Portal.CLI.Infrastructure;

/// <summary>An error caused by the user's input, shown without a stack trace.</summary>
internal sealed class CliException(string message) : Exception(message);
