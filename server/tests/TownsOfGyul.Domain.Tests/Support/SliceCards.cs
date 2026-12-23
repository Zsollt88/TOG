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

    // Trading burrow: "Activate and choose one of your opponent's active buildings. You gain those
    // resources (not VP) which that building can produce. Your opponent gains 1 VP immediately."
    public static BuildingDefinition TradingBurrow()
    {
        TargetSpec opponentActiveBuilding = new TargetSpec(
            EffectRecipient.Opponent,
            new TargetFilter(Category: CardCategory.Building, State: CardStateFilter.Active),
            TargetSelection.PlayerChosen,
            TargetCount.Exactly(1));
        EffectDefinition copy = new EffectDefinition(EffectTrigger.OnActivate, EffectDuration.Instant, new GainTargetProduction(), Target: opponentActiveBuilding);
        EffectDefinition gift = new EffectDefinition(EffectTrigger.OnActivate, EffectDuration.Instant, new GainVictoryPoints(1, EffectRecipient.Opponent));
        return TestDefinitions.Building("trading burrow", BuildingLevel.II, effects: new[] { copy, gift }, faction: Faction.Merchant);
    }

    // Engineer: "Pay X Gold. Reduce the building cost of a selected building X."
    public static PersonDefinition Engineer()
    {
        TargetSpec ownFaceDownBuilding = new TargetSpec(
            EffectRecipient.Self,
            new TargetFilter(Category: CardCategory.Building, State: CardStateFilter.FaceDown),
            TargetSelection.PlayerChosen,
            TargetCount.Exactly(1));
        CardCost payX = new CardCost(ResourceAmount.None, ResourceKind.Gold);
        EffectDefinition discount = new EffectDefinition(EffectTrigger.OnActivate, EffectDuration.ThisRound, new ModifyCost(), payX, ownFaceDownBuilding);
        CardCost playCost = new CardCost(new ResourceAmount(Gold: 1, Common: 1));
        return TestDefinitions.Person("engineer", capacityCost: 1, playCost: playCost, faction: Faction.Scientist, effects: new[] { discount });
    }

    // Test-only event: blocks all of your Hunters, to exercise Automatic targets.
    public static EventDefinition HuntersCall()
    {
        TargetSpec allHunters = new TargetSpec(EffectRecipient.Self, new TargetFilter(DefinitionId: "hunter"), TargetSelection.Automatic, TargetCount.All);
        EffectDefinition block = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.ThisRound, new SetStatus(StatusFlags.Blocked), Target: allHunters);
        return TestDefinitions.Event("hunters call", effects: new[] { block });
    }

    // Test-only event: block X of the opponent's townsfolk, X paid in gold.
    public static EventDefinition Strike()
    {
        TargetSpec xOpponentTownsfolk = new TargetSpec(EffectRecipient.Opponent, new TargetFilter(Category: CardCategory.Person), TargetSelection.PlayerChosen, TargetCount.EqualsX);
        EffectDefinition block = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.ThisRound, new SetStatus(StatusFlags.Blocked), Target: xOpponentTownsfolk);
        return TestDefinitions.Event("strike", playCost: new CardCost(ResourceAmount.None, ResourceKind.Gold), effects: new[] { block });
    }
}
