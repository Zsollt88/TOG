using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Resolution;

// The ProductionCalculation hook's question: what does this card yield right now?
public sealed record ProductionQuery(GameState State, PlayerId Owner, CardInstance Card, CardDefinition Definition);
