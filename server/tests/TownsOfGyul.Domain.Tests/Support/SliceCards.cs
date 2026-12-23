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

    // Lava spinner: "Produce 2 VP in the Scoring phase".
    public static BuildingDefinition LavaSpinner()
    {
        EffectDefinition scoring = new EffectDefinition(EffectTrigger.OnScoring, EffectDuration.Instant, new GainVictoryPoints(2));
        return TestDefinitions.Building("lava spinner", BuildingLevel.II, effects: new[] { scoring }, faction: Faction.Merchant);
    }

    // Fisher of dead fish: "Every of your townfolks from the Worker faction produce 1 additional of its
    // resource types. +1 VP per your active (face-up, non-blocked) Religious buildings at Scoring."
    public static PersonDefinition FisherOfDeadFish()
    {
        TargetFilter workerTownsfolk = new TargetFilter(Category: CardCategory.Person, Faction: Faction.Worker);
        EffectDefinition boost = new EffectDefinition(
            EffectTrigger.Continuous,
            EffectDuration.WhileInPlay,
            new ModifyProduction(EffectRecipient.Self, workerTownsfolk, ProductionModification.AddToEachProducedKind, 1));

        TargetFilter activeReligiousBuildings = new TargetFilter(Category: CardCategory.Building, Faction: Faction.Religious, State: CardStateFilter.Active);
        EffectDefinition scoring = new EffectDefinition(
            EffectTrigger.OnScoring,
            EffectDuration.Instant,
            new GainVictoryPointsPerCard(1, activeReligiousBuildings));

        CardCost cost = new CardCost(new ResourceAmount(Gold: 1, Common: 2, Rare: 3));
        return TestDefinitions.Person("fisher of dead fish", capacityCost: 5, townId: "Ice Tusk", playCost: cost, faction: Faction.Religious, effects: new[] { boost, scoring });
    }

    // Delayed cargo: "The first level building does not produce their resource the opponent's next round."
    public static EventDefinition DelayedCargo()
    {
        TargetFilter levelOneBuildings = new TargetFilter(Category: CardCategory.Building, Level: BuildingLevel.I);
        EffectDefinition suppress = new EffectDefinition(
            EffectTrigger.OnPlay,
            EffectDuration.NextOpponentRound,
            new ModifyProduction(EffectRecipient.Opponent, levelOneBuildings, ProductionModification.ProduceNothing));

        CardCost cost = new CardCost(new ResourceAmount(Gold: 2));
        return TestDefinitions.Event("delayed cargo", townId: "Ice Tusk", playCost: cost, effects: new[] { suppress });
    }
}
