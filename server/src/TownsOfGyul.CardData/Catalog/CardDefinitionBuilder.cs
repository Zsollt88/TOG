using TownsOfGyul.CardData.Rules;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Catalog;

// Merges a card's printed text with its authored rules into one Domain definition (D4).
public static class CardDefinitionBuilder
{
    public static CardDefinition Build(CardText text, CardRules rules)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(rules);
        Production? production = RulesMapper.ToProduction(text.Production);
        PlayRestriction[] restrictions = rules.Restrictions.Select(RulesMapper.ToRestriction).ToArray();
        EffectDefinition[] effects = rules.Effects.Select(RulesMapper.ToEffect).ToArray();

        switch (text.Category)
        {
            case CardCategory.Building:
                return new BuildingDefinition(
                    RequireLevel(text),
                    text.Id,
                    text.Name,
                    text.TownId,
                    text.Faction,
                    production,
                    rules.Prerequisites,
                    restrictions,
                    text.AbilityText,
                    effects);
            case CardCategory.Person:
                return new PersonDefinition(
                    RequireCapacity(text),
                    RulesMapper.ToCost(text.Cost),
                    text.Id,
                    text.Name,
                    text.TownId,
                    text.Faction,
                    production,
                    rules.Prerequisites,
                    restrictions,
                    text.AbilityText,
                    effects);
            case CardCategory.Event:
                return new EventDefinition(
                    RulesMapper.ToCost(text.Cost),
                    text.Id,
                    text.Name,
                    text.TownId,
                    text.Faction,
                    production,
                    rules.Prerequisites,
                    restrictions,
                    text.AbilityText,
                    effects);
            default:
                throw new ArgumentException($"Unknown category '{text.Category}'.", nameof(text));
        }
    }

    private static BuildingLevel RequireLevel(CardText text)
    {
        if (text.Level is null)
        {
            throw new ArgumentException($"Building '{text.Id}' has no level.", nameof(text));
        }

        return text.Level.Value;
    }

    private static int RequireCapacity(CardText text)
    {
        if (text.CapacityCost is null)
        {
            throw new ArgumentException($"Person '{text.Id}' has no capacity cost.", nameof(text));
        }

        return text.CapacityCost.Value;
    }
}
