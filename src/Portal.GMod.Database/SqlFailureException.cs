namespace Portal.GMod.Database;

/// <summary>A query that the database refused.</summary>
/// <param name="message">The message of the database.</param>
internal sealed class SqlFailureException(string message) : Exception(message);
