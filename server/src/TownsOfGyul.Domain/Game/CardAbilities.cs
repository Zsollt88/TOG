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

    // The resources the player may name when an effect waives one; empty for every other card.
    // ChosenOption is the index in this list.
    public static IReadOnlyList<ResourceKind> ResourceChoices(IReadOnlyList<EffectDefinition> effects)
    {
        ArgumentNullException.ThrowIfNull(effects);
        bool waivesACost = effects.Any(effect => effect.Action is WaiveCostKind);
        if (waivesACost)
        {
            return Enum.GetValues<ResourceKind>();
        }

        return Array.Empty<ResourceKind>();
    }

    // An event stays on the table when an effect needs it there, i.e. fires later than OnPlay (rules question 10).
    public static bool StaysInPlay(CardDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition.Effects.Any(effect => effect.Trigger != EffectTrigger.OnPlay || effect.Duration == EffectDuration.WhileInPlay);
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
