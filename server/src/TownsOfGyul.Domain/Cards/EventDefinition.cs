using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Cards;

// An event card with a printed play cost.
public sealed record EventDefinition(
    CardCost PlayCost,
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
    public CardCost PlayCost { get; } = EnsureNotNull(PlayCost);

    public override CardCategory Category
    {
        get
        {
            return CardCategory.Event;
        }
    }

    private static CardCost EnsureNotNull(CardCost playCost)
    {
        ArgumentNullException.ThrowIfNull(playCost, nameof(PlayCost));
        return playCost;
    }
}
