using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Catalog;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class GainResourcePerCardHandler : EffectActionHandler<GainResourcePerCard>
{
    private readonly ICardCatalog _catalog;

    public GainResourcePerCardHandler(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    protected override GameState Apply(EffectContext context, GainResourcePerCard action)
    {
        Player receiver = context.State.GetPlayer(context.Controller);
        int matching = CardCounter.Count(receiver, action.Filter, _catalog);
        Player richer = receiver with { Resources = receiver.Resources + action.PerCard.Times(matching) };
        return context.State.WithPlayer(richer);
    }
}
