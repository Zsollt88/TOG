using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Catalog;

// Every card id a definition's effects and restrictions refer to through a TargetFilter.
public static class FilterReferences
{
    public static IEnumerable<string> DefinitionIds(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        IEnumerable<TargetFilter> effectFilters = definition.Effects.SelectMany(FiltersOf);
        IEnumerable<TargetFilter> restrictionFilters = definition.Restrictions.OfType<RequiresInPlay>().Select(required => required.Filter);
        foreach (TargetFilter filter in effectFilters.Concat(restrictionFilters))
        {
            if (filter.DefinitionId is not null)
            {
                yield return filter.DefinitionId;
            }
        }
    }

    private static IEnumerable<TargetFilter> FiltersOf(EffectDefinition effect)
    {
        if (effect.Target is not null)
        {
            yield return effect.Target.Filter;
        }

        if (effect.Action is GainVictoryPointsPerCard perCard)
        {
            yield return perCard.Filter;
        }

        if (effect.Action is ModifyProduction production)
        {
            yield return production.Filter;
        }

        if (effect.Action is ProducePerCard produce)
        {
            yield return produce.Filter;
        }

        if (effect.Action is GainResourcePerCard gain)
        {
            yield return gain.Filter;
        }
    }
}
