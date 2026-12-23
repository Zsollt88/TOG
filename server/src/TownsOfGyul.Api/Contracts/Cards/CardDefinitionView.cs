using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Api.Contracts.Cards;

// Public catalog entry for GET /api/cards: printed text plus what the client needs to render it.
// Pending means the printed ability is not implemented yet.
public sealed record CardDefinitionView(
    string Id,
    string Name,
    string? TownId,
    CardCategory Category,
    Faction? Faction,
    BuildingLevel? Level,
    int? CapacityCost,
    CostView? PlayCost,
    IReadOnlyList<ResourceView>? Production,
    string AbilityText,
    IReadOnlyList<string> Prerequisites,
    bool Pending);

// Variable names the resource paid as X, if the cost has one.
public sealed record CostView(int Gold, int Common, int Rare, ResourceKind? Variable);
