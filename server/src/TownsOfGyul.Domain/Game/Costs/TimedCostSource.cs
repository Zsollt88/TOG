using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Costs;

// Running cost effects of the building's owner that picked this building.
// Waivers come first, so a discount is never spent on a resource that is free anyway.
public sealed class TimedCostSource : IModifierSource<CostQuery, ResourceAmount>
{
    public IEnumerable<IModifier<CostQuery, ResourceAmount>> ModifiersFor(CostQuery query)
    {
        ActiveEffect[] onThisBuilding = query.State.ActiveEffects.Where(active => Reaches(active, query)).ToArray();
        foreach (ActiveEffect active in onThisBuilding.Where(active => active.Effect.Action is WaiveCostKind))
        {
            yield return new CostKindWaiver((ResourceKind)active.ChosenOption);
        }

        foreach (ActiveEffect active in onThisBuilding)
        {
            if (active.Effect.Action is ModifyCost change)
            {
                yield return new CostReduction(change.ReductionFor(active.X));
            }
        }
    }

    private static bool Reaches(ActiveEffect active, CostQuery query)
    {
        bool ownBuilding = active.Controller == query.Owner;
        bool picked = active.TargetIds.Contains(query.BuildingId);
        return ownBuilding && picked && active.IsActiveIn(query.State.Round);
    }
}
