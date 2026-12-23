namespace TownsOfGyul.Domain.Game.Actions;

// The one-time mulligan: return these cards, draw that many, shuffle them back.
public sealed record MulliganAction(PlayerId Player, IReadOnlyList<Guid> ReturnedCardIds) : SetupAction(Player);
