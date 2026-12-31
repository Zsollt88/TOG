using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// Continuous ModifyProduction effects of cards in play, re-read on every query,
// so cards that enter play later are picked up automatically.
public sealed class ContinuousProductionSource : IModifierSource<ProductionQuery, ResourceAmount>
{
    private readonly ICardCatalog _catalog;

    public ContinuousProductionSource(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    public IEnumerable<IModifier<ProductionQuery, ResourceAmount>> ModifiersFor(ProductionQuery query)
    {
        foreach (Player player in query.State.Players)
        {
            foreach (CardInstance card in player.ActiveCardsInPlay())
            {
                CardDefinition definition = _catalog.Get(card.DefinitionId);
                foreach (EffectDefinition effect in definition.Effects)
                {
                    if (effect.Trigger != EffectTrigger.Continuous || effect.Action is not ModifyProduction change)
                    {
                        continue;
                    }

                    ProductionModifier modifier = new ProductionModifier(player.Id, change, _catalog);
                    if (modifier.AppliesTo(query))
                    {
                        yield return modifier;
                    }
                }
            }
        }
    }
}
