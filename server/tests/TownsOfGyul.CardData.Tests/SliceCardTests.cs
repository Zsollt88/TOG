using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Tests;

// The JSON-authored slice cards equal the definitions the Domain tests proved in Phase 1.
public sealed class SliceCardTests
{
    private readonly SeedCardCatalog _catalog = CardCatalogLoader.LoadEmbedded();

    [Fact]
    public void Furnace_is_a_plain_level_one_producer()
    {
        BuildingDefinition furnace = Assert.IsType<BuildingDefinition>(_catalog.Get("furnace"));

        Assert.Equal(BuildingLevel.I, furnace.Level);
        Assert.Equal(Production.Single(new ResourceAmount(Common: 1)), furnace.ProductionYield);
        Assert.Empty(furnace.Effects);
    }

    [Fact]
    public void Alloy_pays_to_produce_a_rare()
    {
        EffectDefinition expected = new EffectDefinition(
            EffectTrigger.OnActivate,
            EffectDuration.Instant,
            new GainResource(new ResourceAmount(Rare: 1)),
            new CardCost(new ResourceAmount(Gold: 1, Common: 1)));

        Assert.Equal(expected, Assert.Single(_catalog.Get("alloy").Effects));
    }

    [Fact]
    public void Drilling_down_costs_and_gains_as_printed()
    {
        EventDefinition drilling = Assert.IsType<EventDefinition>(_catalog.Get("drilling down"));
        EffectDefinition expected = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.Instant, new GainResource(new ResourceAmount(Rare: 3)));

        Assert.Equal(new CardCost(new ResourceAmount(Gold: 2, Common: 1)), drilling.PlayCost);
        Assert.Equal(expected, Assert.Single(drilling.Effects));
    }

    [Theory]
    [InlineData("lava spinner", 2)]
    [InlineData("stone arch dome", 2)]
    [InlineData("crystal pipeline network", 2)]
    [InlineData("ice obelisk", 2)]
    [InlineData("trading house", 2)]
    [InlineData("fishing net weaver", 2)]
    [InlineData("ilirith generator", 5)]
    public void Scoring_buildings_produce_victory_points_every_round(string id, int points)
    {
        EffectDefinition expected = new EffectDefinition(EffectTrigger.OnScoring, EffectDuration.Instant, new GainVictoryPoints(points));

        Assert.Equal(expected, Assert.Single(_catalog.Get(id).Effects));
    }

    [Fact]
    public void Fisher_of_dead_fish_boosts_workers_and_scores_religious_buildings()
    {
        IReadOnlyList<EffectDefinition> effects = _catalog.Get("fisher of dead fish").Effects;
        TargetFilter workers = new TargetFilter(Category: CardCategory.Person, Faction: Faction.Worker);
        TargetFilter religious = new TargetFilter(Category: CardCategory.Building, Faction: Faction.Religious, State: CardStateFilter.Active);

        Assert.Equal(2, effects.Count);
        Assert.Equal(new ModifyProduction(EffectRecipient.Self, workers, ProductionModification.AddToEachProducedKind, 1), effects[0].Action);
        Assert.Equal(EffectDuration.WhileInPlay, effects[0].Duration);
        Assert.Equal(new GainVictoryPointsPerCard(1, religious), effects[1].Action);
    }

    [Fact]
    public void Delayed_cargo_stops_the_opponents_level_one_buildings_next_round()
    {
        EffectDefinition effect = Assert.Single(_catalog.Get("delayed cargo").Effects);
        TargetFilter levelOne = new TargetFilter(Category: CardCategory.Building, Level: BuildingLevel.I);

        Assert.Equal(EffectDuration.NextOpponentRound, effect.Duration);
        Assert.Equal(new ModifyProduction(EffectRecipient.Opponent, levelOne, ProductionModification.ProduceNothing), effect.Action);
    }

    [Fact]
    public void Trading_burrow_copies_a_chosen_building_and_gifts_one_vp()
    {
        IReadOnlyList<EffectDefinition> effects = _catalog.Get("trading burrow").Effects;
        TargetSpec chosen = new TargetSpec(
            EffectRecipient.Opponent,
            new TargetFilter(Category: CardCategory.Building, State: CardStateFilter.Active),
            TargetSelection.PlayerChosen,
            TargetCount.Exactly(1));

        Assert.Equal(new GainTargetProduction(), effects[0].Action);
        Assert.Equal(chosen, effects[0].Target);
        Assert.Equal(new GainVictoryPoints(1, EffectRecipient.Opponent), effects[1].Action);
    }

    [Fact]
    public void Engineer_pays_x_gold_to_discount_a_face_down_building()
    {
        PersonDefinition engineer = Assert.IsType<PersonDefinition>(_catalog.Get("engineer"));
        EffectDefinition effect = Assert.Single(engineer.Effects);

        Assert.Equal(new CardCost(new ResourceAmount(Gold: 1, Common: 1)), engineer.PlayCost);
        Assert.Equal(new CardCost(ResourceAmount.None, ResourceKind.Gold), effect.ActivationCost);
        Assert.Equal(new ModifyCost(), effect.Action);
        Assert.Equal(CardStateFilter.FaceDown, effect.Target!.Filter.State);
        Assert.Equal(EffectDuration.ThisRound, effect.Duration);
    }
}
