using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Options;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class ActionOptionsQueryTests
{
    private readonly GameEngine _engine = TestGames.Engine();
    private readonly ActionOptionsQuery _query;

    public ActionOptionsQueryTests()
    {
        _query = GameEngineFactory.CreateOptionsQuery(TestGames.Catalog(), _engine);
    }

    private static (GameState State, Guid Id) FaceUpBuilding(GameState state, PlayerId id, string definitionId, BuildingLevel level)
    {
        Player player = state.GetPlayer(id);
        PlacedBuilding old = player.Buildings.Buildings.Last(building => building.Level == level && !building.Card.IsFaceUp);
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Building) with { IsFaceUp = true };
        Player changed = player with { Buildings = player.Buildings.Replace(old.Card.InstanceId, new PlacedBuilding(card, level)) };
        return (state.WithPlayer(changed), card.InstanceId);
    }

    private static ActionOption Single(IEnumerable<ActionOption> options, ActionKind kind, Guid? cardId = null)
    {
        return Assert.Single(options, option => option.Kind == kind && (cardId is null || option.CardId == cardId));
    }

    [Fact]
    public void Setup_OffersKeepAndMulligan_UntilThePlayerIsReady()
    {
        GameState state = TestGames.NewGame();

        IReadOnlyList<ActionOption> before = _query.For(state, PlayerId.One);
        Assert.Equal(new[] { ActionKind.KeepHand, ActionKind.Mulligan }, before.Select(option => option.Kind));
        Assert.All(before, option => Assert.True(option.IsAvailable));

        GameState kept = TestGames.MustApply(_engine, state, new KeepHandAction(PlayerId.One));
        IReadOnlyList<ActionOption> after = _query.For(kept, PlayerId.One);
        Assert.All(after, option => Assert.False(option.IsAvailable));
        Assert.Equal("You already kept your opening hand.", after[0].Reason);
    }

    [Fact]
    public void Activation_TheWaitingSeatSeesEveryOptionRefusedWithTheEnginesReason()
    {
        GameState state = TestGames.InActivation(_engine);

        IReadOnlyList<ActionOption> waiting = _query.For(state, PlayerId.Two);

        Assert.NotEmpty(waiting);
        Assert.All(waiting, option =>
        {
            Assert.False(option.IsAvailable);
            Assert.Equal("It is not your turn.", option.Reason);
        });
        Assert.True(Single(_query.For(state, PlayerId.One), ActionKind.Pass).IsAvailable);
    }

    [Fact]
    public void Activation_ListsFaceUpCardsToTap_FaceDownBuildingsToReveal_AndHandCards()
    {
        GameState state = TestGames.InActivation(_engine);
        Player one = state.PlayerOne;

        IReadOnlyList<ActionOption> options = _query.For(state, PlayerId.One);

        int faceUp = one.Buildings.Buildings.Count(building => building.Card.IsFaceUp);
        int faceDown = one.Buildings.Buildings.Count - faceUp;
        Assert.Equal(faceUp, options.Count(option => option.Kind == ActionKind.Activate));
        Assert.Equal(faceDown, options.Count(option => option.Kind == ActionKind.Reveal));
        Assert.Equal(one.Hand.Cards.Count, options.Count(option => option.Kind == ActionKind.Play));
    }

    [Fact]
    public void Reveal_ShowsTheCost_AndIsRefusedWhenThePlayerCanNotPay()
    {
        GameState state = TestGames.InActivation(_engine);
        Guid faceDown = state.PlayerOne.Buildings.Buildings.First(building => !building.Card.IsFaceUp).Card.InstanceId;

        ActionOption reveal = Single(_query.For(state, PlayerId.One), ActionKind.Reveal, faceDown);

        Assert.False(reveal.Cost.IsEmpty);
        Assert.False(reveal.IsAvailable);
        Assert.Equal("You can not pay to reveal this building.", reveal.Reason);

        GameState rich = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 20, Common: 20, Rare: 20));
        Assert.True(Single(_query.For(rich, PlayerId.One), ActionKind.Reveal, faceDown).IsAvailable);
    }

    [Fact]
    public void Activate_AUsedCard_IsRefused()
    {
        GameState state = TestGames.InActivation(_engine);
        Guid furnace = state.PlayerOne.Buildings.Buildings.First(building => building.Card.IsFaceUp).Card.InstanceId;
        GameState tapped = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, furnace));
        tapped = TestGames.MustApply(_engine, tapped, new PassAction(PlayerId.Two));

        ActionOption activate = Single(_query.For(tapped, PlayerId.One), ActionKind.Activate, furnace);

        Assert.False(activate.IsAvailable);
        Assert.Equal("That card was already used this round.", activate.Reason);
    }

    [Fact]
    public void Activate_AChoiceCard_ListsTheLegalTargets()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(TestGames.InActivation(_engine), PlayerId.One, "trading burrow", BuildingLevel.II);
        Guid[] theirFaceUp = state.PlayerTwo.Buildings.Buildings
            .Where(building => building.Card.IsFaceUp)
            .Select(building => building.Card.InstanceId)
            .ToArray();

        ActionOption activate = Single(_query.For(state, PlayerId.One), ActionKind.Activate, burrow);

        Assert.True(activate.IsAvailable);
        Assert.NotNull(activate.Targets);
        Assert.Equal(TargetCountKind.Exactly, activate.Targets.CountKind);
        Assert.Equal(1, activate.Targets.Count);
        Assert.Equal(EffectRecipient.Opponent, activate.Targets.Owner);
        Assert.Equal(theirFaceUp.Order(), activate.Targets.LegalTargetIds.Order());
    }

    [Fact]
    public void Activate_WithoutEnoughTargets_IsRefusedWithTheTargetReason()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(TestGames.InActivation(_engine), PlayerId.One, "trading burrow", BuildingLevel.II);
        Player two = state.PlayerTwo;
        GameState noTargets = state.WithPlayer(two with { Buildings = two.Buildings.MapCards(card => card with { IsFaceUp = false }) });

        ActionOption activate = Single(_query.For(noTargets, PlayerId.One), ActionKind.Activate, burrow);

        Assert.False(activate.IsAvailable);
        Assert.Equal("There are not enough legal targets for this ability.", activate.Reason);
        Assert.Empty(activate.Targets!.LegalTargetIds);
    }

    [Fact]
    public void Play_AnXCard_CapsXByGoldAndByTheTargetsXWouldPick()
    {
        GameState state = TestGames.InActivation(_engine);
        (state, Guid strike) = TestGames.PutInHand(state, PlayerId.One, "strike");
        state = TestGames.PutInTownsfolk(state, PlayerId.Two, "miner");
        state = TestGames.PutInTownsfolk(state, PlayerId.Two, "miner");

        GameState poor = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1));
        ActionOption one = Single(_query.For(poor, PlayerId.One), ActionKind.Play, strike);
        Assert.Equal(ResourceKind.Gold, one.XResource);
        Assert.Equal(1, one.MaxX);

        GameState rich = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 5));
        ActionOption capped = Single(_query.For(rich, PlayerId.One), ActionKind.Play, strike);
        Assert.Equal(2, capped.MaxX);
        Assert.Equal(TargetCountKind.EqualsX, capped.Targets!.CountKind);
        Assert.True(capped.IsAvailable);
    }

    [Fact]
    public void Place_WithAFreeSlot_OffersTheSlotAndEveryReplacementOfThatLevel()
    {
        GameState state = TestGames.InActivation(_engine);
        (state, Guid furnace) = TestGames.PutInHand(state, PlayerId.One, "furnace");
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 5));

        ActionOption[] placements = Placements(state, furnace);

        Assert.Single(placements, option => option.ReplacedBuildingId is null);
        Assert.Equal(state.PlayerOne.Buildings.CountAtLevel(BuildingLevel.I), placements.Count(option => option.ReplacedBuildingId is not null));
        Assert.All(placements, option =>
        {
            Assert.True(option.IsAvailable);
            Assert.Equal(new ResourceAmount(Gold: 1), option.Cost);
        });
    }

    [Fact]
    public void Place_IntoAFullLevel_OffersOnlyReplacements()
    {
        GameState state = TestGames.InActivation(_engine);
        (state, Guid alloy) = TestGames.PutInHand(state, PlayerId.One, "alloy");

        ActionOption[] placements = Placements(state, alloy);

        Assert.Equal(BuildingLevelLimits.For(BuildingLevel.II), placements.Length);
        Assert.All(placements, option =>
        {
            Assert.NotNull(option.ReplacedBuildingId);
            Assert.Equal(new ResourceAmount(Gold: 3), option.Cost);
            Assert.Equal("You can not pay for this building.", option.Reason);
        });
    }

    private ActionOption[] Placements(GameState state, Guid handCardId)
    {
        return _query.For(state, PlayerId.One).Where(option => option.Kind == ActionKind.Place && option.CardId == handCardId).ToArray();
    }

    [Fact]
    public void GameOver_OffersNothing()
    {
        GameState state = TestGames.InActivation(_engine) with { Outcome = new GameOutcome(PlayerId.One, GameEndReason.VictoryPoints) };

        Assert.Empty(_query.For(state, PlayerId.One));
    }

    // A bot taking random available options must always be accepted and must reach the end.
    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(42)]
    public void RandomAvailableOptions_AreAlwaysAccepted_AndTheGameEnds(int seed)
    {
        Random random = new Random(seed);
        GameState state = TestGames.NewGame(seed);
        int steps = 0;

        while (!state.IsOver)
        {
            Assert.True(steps < 5000, "The game did not end.");
            PlayerId seat = SeatToAct(state);
            ActionOption[] available = _query.For(state, seat).Where(option => option.IsAvailable).ToArray();
            Assert.NotEmpty(available);

            ActionOption chosen = available[random.Next(available.Length)];
            ActionResult result = _engine.Apply(state, chosen.Probe);
            Assert.True(result.Accepted, $"{chosen.Kind} was offered but refused: {result.RejectionReason}");
            state = result.State;
            steps++;
        }
    }

    private static PlayerId SeatToAct(GameState state)
    {
        if (state.Phase == TurnPhase.Setup && state.PlayerOne.IsReady)
        {
            return PlayerId.Two;
        }

        if (state.Phase == TurnPhase.Setup)
        {
            return PlayerId.One;
        }

        return state.ActivePlayer;
    }
}
