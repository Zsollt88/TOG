using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Cards;

// Has no cost field: a building's cost depends on game state, not on the card.
public sealed record BuildingDefinition(
    BuildingLevel Level,
    string Id,
    string Name,
    string? TownId,
    Faction? Faction,
    Production? ProductionYield,
    IReadOnlyList<string> Prerequisites,
    IReadOnlyList<PlayRestriction> Restrictions,
    string RawAbilityText,
    IReadOnlyList<EffectDefinition> Effects)
    : CardDefinition(Id, Name, TownId, Faction, ProductionYield, Prerequisites, Restrictions, RawAbilityText, Effects)
{
    public override CardCategory Category
    {
        get
        {
            return CardCategory.Building;
        }
    }
}
