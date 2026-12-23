using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Costs;

// The CostCalculation hook's question: what does revealing this building cost its owner now?
public sealed record CostQuery(GameState State, PlayerId Owner, Guid BuildingId, BuildingLevel Level);
