using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// Timed ModifyProduction effects stored on the game, active only in their round window.
public sealed class TimedProductionSource : IModifierSource<ProductionQuery, ResourceAmount>
{
    private readonly ICardCatalog _catalog;

    public TimedProductionSource(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    public IEnumerable<IModifier<ProductionQuery, ResourceAmount>> ModifiersFor(ProductionQuery query)
    {
        // Conversions run last, so a bonus counts the same whether it came before or after.
        foreach (ActiveEffect active in query.State.ActiveEffects.OrderBy(IsConversion))
        {
            if (!active.IsActiveIn(query.State.Round) || active.Effect.Action is not ModifyProduction change)
            {
                continue;
            }

            if (!ReachesCard(active, query.Card.InstanceId))
            {
                continue;
            }

            ProductionModifier modifier = new ProductionModifier(active.Controller, change, _catalog);
            if (modifier.AppliesTo(query))
            {
                yield return modifier;
            }
        }
    }

    private static bool IsConversion(ActiveEffect active)
    {
        return active.Effect.Action is ModifyProduction { Modification: ProductionModification.ConvertCommonToRare };
    }

    // An effect with picked targets touches only those; any other goes by its filter alone.
    private static bool ReachesCard(ActiveEffect active, Guid cardId)
    {
        if (active.Effect.Target is null || active.Effect.Target.Selection != TargetSelection.PlayerChosen)
        {
            return true;
        }

        return active.TargetIds.Contains(cardId);
    }
}
