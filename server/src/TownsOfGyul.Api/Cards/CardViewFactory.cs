using TownsOfGyul.Api.Contracts.Cards;
using TownsOfGyul.Api.Games;
using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Api.Cards;

// CardDefinition -> public catalog entry. Effects stay server-side; the text is what players read.
public static class CardViewFactory
{
    public static CardDefinitionView Create(CardDefinition definition, SeedCardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(catalog);
        BuildingLevel? level = null;
        int? capacity = null;
        CostView? cost = null;

        switch (definition)
        {
            case BuildingDefinition building:
                level = building.Level;
                break;
            case PersonDefinition person:
                capacity = person.CapacityCost;
                cost = ToCost(person.PlayCost);
                break;
            case EventDefinition card:
                cost = ToCost(card.PlayCost);
                break;
        }

        return new CardDefinitionView(
            definition.Id,
            definition.Name,
            definition.TownId,
            definition.Category,
            definition.Faction,
            level,
            capacity,
            cost,
            definition.ProductionYield?.Options.Select(GameViewFactory.ToResources).ToArray(),
            definition.RawAbilityText,
            definition.Prerequisites,
            catalog.IsPending(definition.Id));
    }

    private static CostView ToCost(CardCost cost)
    {
        return new CostView(cost.Fixed.Gold, cost.Fixed.Common, cost.Fixed.Rare, cost.VariableResource);
    }
}
