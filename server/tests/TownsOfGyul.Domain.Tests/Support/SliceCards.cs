using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Tests.Support;

// The representative card slice, authored from the text in Cards/ (PLAN.md section 4).
public static class SliceCards
{
    // Furnace: "Produce: 1 common resource", no ability.
    public static BuildingDefinition Furnace()
    {
        return TestDefinitions.Building("furnace", BuildingLevel.I, production: Production.Single(new ResourceAmount(Common: 1)));
    }

    // Alloy: "Activate and pay 1 common resource + 1 gold then produce 1 rare resource".
    public static BuildingDefinition Alloy()
    {
        CardCost cost = new CardCost(new ResourceAmount(Gold: 1, Common: 1));
        EffectDefinition ability = new EffectDefinition(
            EffectTrigger.OnActivate,
            EffectDuration.Instant,
            new GainResource(new ResourceAmount(Rare: 1)),
            cost);
        return TestDefinitions.Building("alloy", BuildingLevel.II, effects: new[] { ability });
    }

    // Drilling down: "Gold cost: 2, Common resource cost: 1. Gain 3 rare resources."
    public static EventDefinition DrillingDown()
    {
        CardCost cost = new CardCost(new ResourceAmount(Gold: 2, Common: 1));
        EffectDefinition gain = new EffectDefinition(
            EffectTrigger.OnPlay,
            EffectDuration.Instant,
            new GainResource(new ResourceAmount(Rare: 3)));
        return TestDefinitions.Event("drilling down", playCost: cost, effects: new[] { gain });
    }

    // Drill house: "2 common + 1 gold / 1 rare + 1 gold" (an OR-production).
    public static BuildingDefinition DrillHouse()
    {
        ResourceAmount[] options = new[]
        {
            new ResourceAmount(Gold: 1, Common: 2),
            new ResourceAmount(Gold: 1, Rare: 1)
        };
        return TestDefinitions.Building("drill house", BuildingLevel.II, production: new Production(options));
    }

    // Test-only event that lasts while in play, to check events can stay on the table.
    public static EventDefinition LanternFestival()
    {
        EffectDefinition lasting = new EffectDefinition(
            EffectTrigger.Continuous,
            EffectDuration.WhileInPlay,
            new GainVictoryPoints(0));
        return TestDefinitions.Event("lantern festival", effects: new[] { lasting });
    }
}
