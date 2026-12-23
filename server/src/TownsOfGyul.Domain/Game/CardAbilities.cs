using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game;

// Which of a card's effects belong to which action, shared by the handlers and the options query.
public static class CardAbilities
{
    public static IReadOnlyList<EffectDefinition> Activated(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition.Effects.Where(effect => effect.Trigger == EffectTrigger.OnActivate).ToArray();
    }

    public static IReadOnlyList<EffectDefinition> OnPlay(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition.Effects.Where(effect => effect.Trigger == EffectTrigger.OnPlay).ToArray();
    }

    // The printed cost of playing a person or event; null for a building.
    public static CardCost? PlayCost(CardDefinition definition)
    {
        if (definition is PersonDefinition person)
        {
            return person.PlayCost;
        }

        if (definition is EventDefinition gameEvent)
        {
            return gameEvent.PlayCost;
        }

        return null;
    }
}
