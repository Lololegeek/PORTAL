using Portal.GMod.Entities.Model;

namespace Portal.GMod.Networking.UserMessages;

/// <summary>The players who receive a user message or a sound. Players who left are dropped.</summary>
internal sealed class RecipientFilter(bool isUnreliable)
{
    private readonly List<GamePlayer> _players = [];

    public bool IsUnreliable => isUnreliable;

    public IReadOnlyList<GamePlayer> Players
    {
        get
        {
            _players.RemoveAll(player => player.IsRemoved);
            return _players;
        }
    }

    public void Add(GamePlayer player)
    {
        if (!player.IsRemoved && !_players.Contains(player))
        {
            _players.Add(player);
        }
    }

    public void Remove(GamePlayer player) => _players.Remove(player);

    public void RemoveWhere(Predicate<GamePlayer> predicate) => _players.RemoveAll(predicate);
}
