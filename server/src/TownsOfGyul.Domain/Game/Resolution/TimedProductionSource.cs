using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// Timed ModifyProduction effects stored on the game, active only in their round window.
public sealed class TimedProductionSource : IModifierSource<ProductionQuery, ResourceAmount>
{
    public IEnumerable<IModifier<ProductionQuery, ResourceAmount>> ModifiersFor(ProductionQuery query)
    {
        foreach (ActiveEffect active in query.State.ActiveEffects)
        {
            if (!active.IsActiveIn(query.State.Round) || active.Effect.Action is not ModifyProduction change)
            {
                continue;
            }

            ProductionModifier modifier = new ProductionModifier(active.Controller, change);
            if (modifier.AppliesTo(query))
            {
                yield return modifier;
            }
        }
    }
}
