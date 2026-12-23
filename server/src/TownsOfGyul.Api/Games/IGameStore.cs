using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Games;

// Where running games live; in memory for now (PLAN.md Phase 2: multi-game from day one).
public interface IGameStore
{
    GameSession Add(GameState state);

    bool TryGet(Guid gameId, out GameSession session);
}
