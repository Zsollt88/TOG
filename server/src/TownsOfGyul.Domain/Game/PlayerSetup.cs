using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.Domain.Game;

// What one player brings to the table: a town, the starting buildings and a deck.
public sealed record PlayerSetup(string TownId, IReadOnlyList<StarterBuilding> StarterBuildings, IReadOnlyList<CardDefinition> Deck);
