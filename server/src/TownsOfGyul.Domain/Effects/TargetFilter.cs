using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// Which cards an effect is about; every null field means "any".
public sealed record TargetFilter(
    CardCategory? Category = null,
    Faction? Faction = null,
    string? DefinitionId = null,
    BuildingLevel? Level = null,
    CardStateFilter State = CardStateFilter.Any)
{
    public static TargetFilter AnyCard { get; } = new TargetFilter();
}
