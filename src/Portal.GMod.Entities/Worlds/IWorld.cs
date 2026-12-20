namespace Portal.GMod.Entities.Worlds;

/// <summary>The game behind the entities. A game engine adapter implements it.</summary>
public interface IWorld
{
    /// <summary>The map name, without extension.</summary>
    string MapName { get; }

    /// <summary>The number of player slots, from 1 to 128.</summary>
    int MaxPlayers { get; }

    /// <summary>Whether the server has no local player.</summary>
    bool IsDedicated { get; }

    /// <summary>Whether the content of another Source game is available, such as <c>cstrike</c>.</summary>
    /// <param name="game">The folder name of the game.</param>
    bool IsMounted(string game);

    /// <summary>Creates what represents an entity in the game.</summary>
    /// <param name="className">The entity class. The map is <c>worldspawn</c> and players are <c>player</c>.</param>
    /// <returns>The body, or <see langword="null"/> if the class does not exist.</returns>
    IEntityBody? CreateBody(string className);

    /// <summary>Creates what represents an entity whose class is written in Lua.</summary>
    /// <param name="className">The entity class, which the game does not know.</param>
    IEntityBody CreateScriptedBody(string className);

    /// <summary>Shows a message on the screen of a player.</summary>
    /// <param name="player">The body of the player.</param>
    /// <param name="destination">Where to show the message.</param>
    /// <param name="text">The message.</param>
    /// <returns>Whether the player has a screen. Otherwise the message goes to the script output.</returns>
    bool TryShowMessage(IEntityBody player, MessageDestination destination, string text);
}
