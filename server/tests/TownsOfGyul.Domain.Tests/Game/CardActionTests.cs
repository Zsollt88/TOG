using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class CardActionTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    private GameState Start()
    {
        return TestGames.InActivation(_engine);
    }

    private static Guid FaceUpFurnace(Player player)
    {
        return player.Buildings.Buildings.First(building => building.Card.IsFaceUp).Card.InstanceId;
    }

    // Swaps a building in the zone for a face-up copy of another card, same level.
    private static (GameState State, Guid Id) FaceUpBuilding(GameState state, PlayerId id, string definitionId, BuildingLevel level)
    {
        Player player = state.GetPlayer(id);
        PlacedBuilding old = player.Buildings.Buildings.First(building => building.Level == level);
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Building) with { IsFaceUp = true };
        Player changed = player with { Buildings = player.Buildings.Replace(old.Card.InstanceId, new PlacedBuilding(card, level)) };
        return (state.WithPlayer(changed), card.InstanceId);
    }

    [Fact]
    public void ActivatingFurnace_ProducesAndMarksItUsed()
    {
        GameState state = Start();
        Guid furnace = FaceUpFurnace(state.PlayerOne);

        GameState after = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, furnace));

        Assert.Equal(new ResourceAmount(Common: 1), after.PlayerOne.Resources);
        Assert.True(after.PlayerOne.FindInPlay(furnace)!.IsUsed);
    }

    [Fact]
    public void UsedCard_CanNotBeActivatedAgainUntilUpkeep()
    {
        GameState state = Start();
        Guid furnace = FaceUpFurnace(state.PlayerOne);
        state = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, furnace));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));

        ActionResult again = _engine.Apply(state, new ActivateCardAction(PlayerId.One, furnace));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));
        ActionResult nextRound = _engine.Apply(state, new ActivateCardAction(PlayerId.One, furnace));

        Assert.False(again.Accepted);
        Assert.True(nextRound.Accepted, nextRound.RejectionReason);
    }

    [Fact]
    public void FaceDownBuilding_CanNotBeActivated()
    {
        GameState state = Start();
        Guid hidden = state.PlayerOne.Buildings.Buildings.First(building => !building.Card.IsFaceUp).Card.InstanceId;

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, hidden));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void Alloy_NeedsItsCostPaid()
    {
        (GameState state, Guid alloy) = FaceUpBuilding(Start(), PlayerId.One, "alloy", BuildingLevel.II);

        ActionResult broke = _engine.Apply(state, new ActivateCardAction(PlayerId.One, alloy));
        GameState funded = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1, Common: 2));
        GameState after = TestGames.MustApply(_engine, funded, new ActivateCardAction(PlayerId.One, alloy));

        Assert.False(broke.Accepted);
        Assert.Equal(new ResourceAmount(Common: 1, Rare: 1), after.PlayerOne.Resources);
    }

    [Fact]
    public void CardWithNothingToActivate_IsRejected()
    {
        (GameState state, Guid workshop) = FaceUpBuilding(Start(), PlayerId.One, "workshop", BuildingLevel.I);

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, workshop));

        Assert.False(result.Accepted);
    }

    [Theory]
    [InlineData(0, 1, 2, 0)]
    [InlineData(1, 1, 0, 1)]
    public void OrProduction_GivesTheChosenOption(int option, int gold, int common, int rare)
    {
        (GameState state, Guid drillHouse) = FaceUpBuilding(Start(), PlayerId.One, "drill house", BuildingLevel.II);

        GameState after = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, drillHouse, ChosenOption: option));

        Assert.Equal(new ResourceAmount(gold, common, rare), after.PlayerOne.Resources);
    }

    [Fact]
    public void MissingProductionOption_IsRejected()
    {
        (GameState state, Guid drillHouse) = FaceUpBuilding(Start(), PlayerId.One, "drill house", BuildingLevel.II);

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, drillHouse, ChosenOption: 2));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void DrillingDown_PaysAndGivesThreeRareThenGoesToDiscard()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 2, Common: 1));
        (state, Guid card) = TestGames.PutInHand(state, PlayerId.One, "drilling down");

        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, card));

        Assert.Equal(new ResourceAmount(Rare: 3), after.PlayerOne.Resources);
        Assert.Contains(after.PlayerOne.Discard.Cards, discarded => discarded.InstanceId == card);
        Assert.False(after.PlayerOne.Townsfolk.Contains(card));
    }

    [Fact]
    public void DrillingDown_WithoutTheCost_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 2));
        (state, Guid card) = TestGames.PutInHand(state, PlayerId.One, "drilling down");

        ActionResult result = _engine.Apply(state, new PlayCardAction(PlayerId.One, card));

        Assert.False(result.Accepted);
        Assert.Same(state, result.State);
    }

    [Fact]
    public void LastingEvent_StaysInTheTownsfolkZoneWithoutCapacity()
    {
        (GameState state, Guid card) = TestGames.PutInHand(Start(), PlayerId.One, "lantern festival");

        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, card));

        Assert.True(after.PlayerOne.Townsfolk.Contains(card));
        Assert.Equal(0, after.PlayerOne.Townsfolk.UsedCapacity);
    }

    [Fact]
    public void PlayingAPerson_UsesCapacityAndEntersFaceUp()
    {
        GameState state = Start();
        Guid miner = state.PlayerOne.Hand.Cards[0].InstanceId;

        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, miner));

        Assert.Equal(1, after.PlayerOne.Townsfolk.UsedCapacity);
        Assert.True(after.PlayerOne.FindInPlay(miner)!.IsFaceUp);
    }

    [Fact]
    public void PersonBeyondCapacity_IsRejected()
    {
        // Three face-up level I buildings give 3 capacity.
        GameState state = Start();
        Guid[] miners = state.PlayerOne.Hand.Cards.Take(4).Select(card => card.InstanceId).ToArray();
        state = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, miners[0]));

        // Player two passes, so player one keeps the turn (D2).
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));
        state = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, miners[1]));
        state = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, miners[2]));

        ActionResult result = _engine.Apply(state, new PlayCardAction(PlayerId.One, miners[3]));

        Assert.False(result.Accepted);
        Assert.Contains("capacity", result.RejectionReason);
    }

    [Fact]
    public void ThirdHunter_IsRejected()
    {
        GameState state = Start();
        state = TestGames.PutInTownsfolk(state, PlayerId.One, "hunter");
        state = TestGames.PutInTownsfolk(state, PlayerId.One, "hunter");
        (state, Guid third) = TestGames.PutInHand(state, PlayerId.One, "hunter");

        ActionResult result = _engine.Apply(state, new PlayCardAction(PlayerId.One, third));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void PlayingABuildingAsACard_IsRejected()
    {
        (GameState state, Guid card) = TestGames.PutInHand(Start(), PlayerId.One, "workshop");

        ActionResult result = _engine.Apply(state, new PlayCardAction(PlayerId.One, card));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void CustomEffect_IsResolvedThroughTheRegistry()
    {
        EffectDefinition custom = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.Instant, new CustomEffect("double-vp"));
        EventDefinition card = TestDefinitions.Event("strange omen", effects: new[] { custom });
        EffectResolver resolver = GameEngineFactory.CreateEffectResolver(TestGames.Catalog(), new ICustomEffect[] { new DoubleVictoryPoints() });
        GameState state = Start();
        state = state.WithPlayer(state.PlayerOne with { VictoryPoints = 4 });

        GameState after = resolver.Resolve(state, PlayerId.One, Guid.NewGuid(), card, EffectTrigger.OnPlay, 0, Array.Empty<Guid>());

        Assert.Equal(8, after.PlayerOne.VictoryPoints);
    }

    [Fact]
    public void UnknownCustomEffect_FailsLoudly()
    {
        EffectDefinition custom = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.Instant, new CustomEffect("missing"));
        EventDefinition card = TestDefinitions.Event("strange omen", effects: new[] { custom });
        EffectResolver resolver = GameEngineFactory.CreateEffectResolver(TestGames.Catalog(), Array.Empty<ICustomEffect>());

        Assert.Throws<InvalidOperationException>(() => resolver.Resolve(Start(), PlayerId.One, Guid.NewGuid(), card, EffectTrigger.OnPlay, 0, Array.Empty<Guid>()));
    }

    private sealed class DoubleVictoryPoints : ICustomEffect
    {
        public string Id
        {
            get
            {
                return "double-vp";
            }
        }

        public GameState Apply(EffectContext context)
        {
            Player player = context.State.GetPlayer(context.Controller);
            return context.State.WithPlayer(player with { VictoryPoints = player.VictoryPoints * 2 });
        }
    }
}
