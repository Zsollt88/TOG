using System.Collections.Concurrent;
using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Games;

// Every game keyed by its id; safe to use from concurrent requests.
public sealed class InMemoryGameStore : IGameStore
{
    private readonly ConcurrentDictionary<Guid, GameSession> _sessions = new ConcurrentDictionary<Guid, GameSession>();

    public GameSession Add(GameState state)
    {
        GameSession session = new GameSession(Guid.NewGuid(), state);
        if (!_sessions.TryAdd(session.Id, session))
        {
            throw new InvalidOperationException("A game with that id already exists.");
        }

        return session;
    }

    public bool TryGet(Guid gameId, out GameSession session)
    {
        bool found = _sessions.TryGetValue(gameId, out GameSession? match);
        session = match!;
        return found;
    }
}
