using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Answers "does this card fit the filter?" using its definition and its current state.
public static class TargetFilterMatcher
{
    public static bool Matches(TargetFilter filter, CardInstance card, CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(definition);

        if (filter.Category is CardCategory category && definition.Category != category)
        {
            return false;
        }

        if (filter.Faction is Faction faction && definition.Faction != faction)
        {
            return false;
        }

        if (filter.DefinitionId is string definitionId && !string.Equals(definition.Id, definitionId, StringComparison.Ordinal))
        {
            return false;
        }

        if (filter.Level is BuildingLevel level && !IsBuildingOfLevel(definition, level))
        {
            return false;
        }

        return MatchesState(filter.State, card);
    }

    private static bool IsBuildingOfLevel(CardDefinition definition, BuildingLevel level)
    {
        if (definition is BuildingDefinition building)
        {
            return building.Level == level;
        }

        return false;
    }

    private static bool MatchesState(CardStateFilter state, CardInstance card)
    {
        switch (state)
        {
            case CardStateFilter.Any:
                return true;
            case CardStateFilter.Active:
                return card.IsFaceUp && !card.Status.HasFlag(StatusFlags.Blocked);
            case CardStateFilter.Used:
                return card.IsUsed;
            case CardStateFilter.Unused:
                return !card.IsUsed;
            case CardStateFilter.FaceDown:
                return !card.IsFaceUp;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown card state filter.");
        }
    }
}
