namespace Portal.Runtime.Abstractions;

/// <summary>The side of a multiplayer game a script runs on.</summary>
public enum ScriptRealm
{
    /// <summary>The script runs on the server.</summary>
    Server,

    /// <summary>The script runs on a player's machine.</summary>
    Client,
}
