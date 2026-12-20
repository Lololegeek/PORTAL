using Portal.GMod.Entities.Model;
using Portal.Runtime.Abstractions;
using Portal.Runtime.Sandbox;

namespace Portal.Core.Simulation;

/// <summary>The computer of a player.</summary>
/// <param name="player">The player, as the server knows it.</param>
/// <param name="machine">The Lua state of the client.</param>
/// <param name="log">Receives the results.</param>
internal sealed class SimulatedClient(GamePlayer player, SimulatedMachine machine, SimulationLog log) : IDisposable
{
    /// <summary>The players of this client, by those of the server.</summary>
    private readonly Dictionary<GamePlayer, GamePlayer> _copies = [];

    /// <summary>The player, as the server knows it.</summary>
    public GamePlayer Player => player;

    /// <summary>Loads the game, or the script when there is none. Players appear as late as in Garry's Mod.</summary>
    /// <param name="request">What to run.</param>
    /// <param name="players">The players of the server.</param>
    public void Load(ScriptRequest request, IReadOnlyList<GamePlayer> players)
    {
        if (request.Server is { } server)
        {
            Execute(() => machine.Environment.Game.Start(server.Gamemode, () => CopyPlayers(players)));
        }
        else
        {
            log.Add(machine.RunScript(), player.Profile.Name);
        }

        Synchronize(players);
    }

    /// <summary>Gives the client the same players as the server.</summary>
    public void Synchronize(IReadOnlyList<GamePlayer> players)
    {
        if (!_copies.Keys.ToHashSet().SetEquals(players))
        {
            Execute(() => CopyPlayers(players));
        }
    }

    /// <summary>Runs host code that calls the Lua functions of the client.</summary>
    public void Execute(Action action) => log.Add(machine.Execute(action), player.Profile.Name);

    /// <summary>Advances the clock of the client.</summary>
    public void Advance(double seconds) => Execute(() => machine.Environment.Timers.Advance(seconds));

    /// <summary>Receives a message of the server.</summary>
    public void Receive(GMod.Networking.Transport.NetworkMessage message) =>
        Execute(() => machine.Environment.Network.Receive(message));

    public void Dispose() => machine.Dispose();

    private void CopyPlayers(IReadOnlyList<GamePlayer> players)
    {
        var manager = machine.Environment.Players;
        foreach (var gone in _copies.Keys.Except(players).ToArray())
        {
            _copies.Remove(gone, out var copy);
            manager.RemoveCopy(copy!);
        }

        foreach (var source in players.Where(source => !_copies.ContainsKey(source)))
        {
            var copy = manager.AddCopy(source.Index, source.UserId, source.Profile);
            _copies.Add(source, copy);
            if (source == player)
            {
                manager.Local = copy;
            }
        }
    }
}
