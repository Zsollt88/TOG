using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Text;

// One card as printed: everything the Markdown says, nothing about how its ability works.
// Production is null when the card produces nothing, or when its ability decides the amount (X).
public sealed record CardText(
    string Id,
    string Name,
    string? TownId,
    CardCategory Category,
    Faction? Faction,
    BuildingLevel? Level,
    int? CapacityCost,
    CostText? Cost,
    IReadOnlyList<ResourceText>? Production,
    string AbilityText);
