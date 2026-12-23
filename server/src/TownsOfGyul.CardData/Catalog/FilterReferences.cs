using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Catalog;

// Every card id a definition's effects refer to through a TargetFilter.
public static class FilterReferences
{
    public static IEnumerable<string> DefinitionIds(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        foreach (EffectDefinition effect in definition.Effects)
        {
            foreach (TargetFilter filter in FiltersOf(effect))
            {
                if (filter.DefinitionId is not null)
                {
                    yield return filter.DefinitionId;
                }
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
    }
}
