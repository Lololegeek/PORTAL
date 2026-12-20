namespace Portal.Runtime.Sandbox;

/// <summary>Describes a server to start before the script.</summary>
/// <param name="Directory">The <c>garrysmod</c> directory of the server.</param>
/// <param name="Gamemode">The name of the gamemode.</param>
public sealed record ServerRequest(string Directory, string Gamemode);
