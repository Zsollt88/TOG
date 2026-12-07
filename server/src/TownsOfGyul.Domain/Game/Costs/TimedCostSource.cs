using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Costs;

// Running ModifyCost effects of the building's owner that picked this building.
public sealed class TimedCostSource : IModifierSource<CostQuery, ResourceAmount>
{
    public IEnumerable<IModifier<CostQuery, ResourceAmount>> ModifiersFor(CostQuery query)
    {
        foreach (ActiveEffect active in query.State.ActiveEffects)
        {
            if (!active.IsActiveIn(query.State.Round) || active.Effect.Action is not ModifyCost change)
            {
                continue;
            }

            bool ownBuilding = active.Controller == query.Owner;
            bool picked = active.TargetIds.Contains(query.BuildingId);
            if (ownBuilding && picked)
            {
                yield return new CostReduction(change.ReductionFor(active.X));
            }
        }
    }
}
