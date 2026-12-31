using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Rules;

// Seed form of a TargetFilter; a missing field means "any".
public sealed record FilterEntry(
    CardCategory? Category = null,
    Faction? Faction = null,
    string? DefinitionId = null,
    BuildingLevel? Level = null,
    CardStateFilter State = CardStateFilter.Any,
    string? NameContains = null,
    int? MinCapacityCost = null,
    ResourceKind? Produces = null);
