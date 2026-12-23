using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Gains what each target would produce, asked through the production hook (no VP).
public sealed class GainTargetProductionHandler : EffectActionHandler<GainTargetProduction>
{
    private readonly ICardCatalog _catalog;
    private readonly ProductionCalculator _production;

    public GainTargetProductionHandler(ICardCatalog catalog, ProductionCalculator production)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(production);
        _catalog = catalog;
        _production = production;
    }

    protected override GameState Apply(EffectContext context, GainTargetProduction action)
    {
        ResourceAmount gained = ResourceAmount.None;
        foreach (Guid targetId in context.TargetIds)
        {
            (PlayerId owner, CardInstance card) = FindOwner(context.State, targetId);
            CardDefinition definition = _catalog.Get(card.DefinitionId);
            int option = Math.Min(context.ChosenOption, OptionCount(definition) - 1);
            ProductionQuery query = new ProductionQuery(context.State, owner, card, definition);
            gained = gained + _production.Calculate(query, Math.Max(0, option));
        }

        Player receiver = context.State.GetPlayer(context.Resolve(action.Recipient));
        return context.State.WithPlayer(receiver with { Resources = receiver.Resources + gained });
    }

    private static int OptionCount(CardDefinition definition)
    {
        if (definition.ProductionYield is null)
        {
            return 1;
        }

        return definition.ProductionYield.Options.Count;
    }

    private static (PlayerId Owner, CardInstance Card) FindOwner(GameState state, Guid targetId)
    {
        foreach (Player player in state.Players)
        {
            CardInstance? card = player.FindInPlay(targetId);
            if (card is not null)
            {
                return (player.Id, card);
            }
        }

        throw new InvalidOperationException("The production target is not in play.");
    }
}
