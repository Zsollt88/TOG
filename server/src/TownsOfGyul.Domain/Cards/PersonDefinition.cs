using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Cards;

// A townsfolk card: takes up town capacity and has a printed play cost.
public sealed record PersonDefinition(
    int CapacityCost,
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
    public int CapacityCost { get; } = EnsureNotNegative(CapacityCost);

    public CardCost PlayCost { get; } = EnsureNotNull(PlayCost);

    public override CardCategory Category
    {
        get
        {
            return CardCategory.Person;
        }
    }

    private static int EnsureNotNegative(int capacityCost)
    {
        if (capacityCost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(CapacityCost), capacityCost, "Capacity cost can not be negative.");
        }

        return capacityCost;
    }

    private static CardCost EnsureNotNull(CardCost playCost)
    {
        ArgumentNullException.ThrowIfNull(playCost, nameof(PlayCost));
        return playCost;
    }
}
