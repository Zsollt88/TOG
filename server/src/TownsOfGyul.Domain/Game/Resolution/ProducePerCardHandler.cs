using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;

namespace TownsOfGyul.Domain.Game.Resolution;

// Lets the source and every targeted card produce, each through the ProductionCalculation hook.
public sealed class ProducePerCardHandler : EffectActionHandler<ProducePerCard>
{
    private readonly ICardCatalog _catalog;
    private readonly ProductionCalculator _production;

    public ProducePerCardHandler(ICardCatalog catalog, ProductionCalculator production)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(production);
        _catalog = catalog;
        _production = production;
    }

    protected override GameState Apply(EffectContext context, ProducePerCard action)
    {
        Player owner = context.State.GetPlayer(context.Controller);
        ResourceAmount printed = action.PerCard.Times(CardCounter.Count(owner, action.Filter, _catalog));

        ResourceAmount gained = Produce(context, owner, context.SourceId, printed);
        Player tapped = owner;
        foreach (Guid helperId in context.TargetIds)
        {
            gained = gained + Produce(context, owner, helperId, printed);
            CardInstance helper = tapped.FindInPlay(helperId)!;
            tapped = tapped.WithCardInPlay(helper with { IsUsed = true });
        }

        return context.State.WithPlayer(tapped with { Resources = tapped.Resources + gained });
    }

    private ResourceAmount Produce(EffectContext context, Player owner, Guid producerId, ResourceAmount printed)
    {
        CardInstance? producer = owner.FindInPlay(producerId);
        if (producer is null)
        {
            throw new InvalidOperationException("The producing card is not in play.");
        }

        ProductionQuery query = new ProductionQuery(context.State, owner.Id, producer, _catalog.Get(producer.DefinitionId));
        return _production.Modify(query, printed);
    }
}
