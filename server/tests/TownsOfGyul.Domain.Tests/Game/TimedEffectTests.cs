using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class TimedEffectTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    private GameState Start()
    {
        return TestGames.InActivation(_engine);
    }

    private GameState EndRound(GameState state)
    {
        state = TestGames.MustApply(_engine, state, new PassAction(state.ActivePlayer));
        return TestGames.MustApply(_engine, state, new PassAction(state.ActivePlayer));
    }

    // Puts a face-up building straight into a player's zone, replacing a face-down one of the same level.
    private static (GameState State, Guid Id) FaceUpBuilding(GameState state, PlayerId id, string definitionId, BuildingLevel level, StatusFlags status = StatusFlags.None)
    {
        Player player = state.GetPlayer(id);
        PlacedBuilding old = player.Buildings.Buildings.Last(building => building.Level == level && !building.Card.IsFaceUp);
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Building) with { IsFaceUp = true, Status = status };
        Player changed = player with { Buildings = player.Buildings.Replace(old.Card.InstanceId, new PlacedBuilding(card, level)) };
        return (state.WithPlayer(changed), card.InstanceId);
    }

    private static Guid FaceUpFurnace(Player player)
    {
        return player.Buildings.Buildings.First(building => building.Card.IsFaceUp && building.Card.DefinitionId == "furnace").Card.InstanceId;
    }

    [Fact]
    public void LavaSpinner_ScoresEveryRound()
    {
        (GameState state, _) = FaceUpBuilding(Start(), PlayerId.One, "lava spinner", BuildingLevel.II);

        GameState afterOne = EndRound(state);
        GameState afterTwo = EndRound(afterOne);

        Assert.Equal(2, afterOne.PlayerOne.VictoryPoints);
        Assert.Equal(4, afterTwo.PlayerOne.VictoryPoints);
        Assert.Equal(0, afterTwo.PlayerTwo.VictoryPoints);
    }

    [Fact]
    public void BlockedLavaSpinner_ScoresNothingThatRound()
    {
        (GameState state, _) = FaceUpBuilding(Start(), PlayerId.One, "lava spinner", BuildingLevel.II, StatusFlags.Blocked);

        GameState afterOne = EndRound(state);
        GameState afterTwo = EndRound(afterOne);

        // Blocked clears at Upkeep, so only the second round scores.
        Assert.Equal(0, afterOne.PlayerOne.VictoryPoints);
        Assert.Equal(2, afterTwo.PlayerOne.VictoryPoints);
    }

    [Fact]
    public void FaceDownLavaSpinner_DoesNotScore()
    {
        (GameState state, Guid spinner) = FaceUpBuilding(Start(), PlayerId.One, "lava spinner", BuildingLevel.II);
        CardInstance hidden = state.PlayerOne.FindInPlay(spinner)! with { IsFaceUp = false };
        state = state.WithPlayer(state.PlayerOne with { Buildings = state.PlayerOne.Buildings.WithCard(hidden) });

        GameState after = EndRound(state);

        Assert.Equal(0, after.PlayerOne.VictoryPoints);
    }

    [Fact]
    public void Fisher_BoostsWorkerTownsfolkPlayedLater()
    {
        // Placed without its capacity cost so the town still has room for the worker.
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "fisher of dead fish");
        (state, Guid worker) = TestGames.PutInHand(state, PlayerId.One, "fisher");
        state = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, worker));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));

        GameState after = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, worker));

        // Printed 1 common, plus 1 for the produced kind.
        Assert.Equal(new ResourceAmount(Common: 2), after.PlayerOne.Resources);
    }

    [Fact]
    public void Fisher_DoesNotBoostBuildingsOrTheOpponent()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "fisher of dead fish", 5);

        GameState mine = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, FaceUpFurnace(state.PlayerOne)));
        state = TestGames.PutInTownsfolk(mine, PlayerId.Two, "fisher", 1);
        Guid theirWorker = state.PlayerTwo.Townsfolk.Entries.Single().Card.InstanceId;
        GameState theirs = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.Two, theirWorker));

        Assert.Equal(new ResourceAmount(Common: 1), mine.PlayerOne.Resources);
        Assert.Equal(new ResourceAmount(Common: 1), theirs.PlayerTwo.Resources);
    }

    [Fact]
    public void Fisher_ScoresPerActiveReligiousBuilding()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "fisher of dead fish", 5);
        (state, _) = FaceUpBuilding(state, PlayerId.One, "chapel", BuildingLevel.I);
        (state, _) = FaceUpBuilding(state, PlayerId.One, "chapel", BuildingLevel.I);
        (state, _) = FaceUpBuilding(state, PlayerId.One, "chapel", BuildingLevel.I, StatusFlags.Blocked);

        GameState after = EndRound(state);

        // The blocked chapel is not "active".
        Assert.Equal(2, after.PlayerOne.VictoryPoints);
    }

    [Fact]
    public void DelayedCargo_SuppressesTheOpponentsLevelOneNextRoundOnly()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 2));
        (state, Guid cargo) = TestGames.PutInHand(state, PlayerId.One, "delayed cargo");
        state = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, cargo));

        // Still round 1: the opponent's furnace produces normally.
        GameState sameRound = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.Two, FaceUpFurnace(state.PlayerTwo)));
        Assert.Equal(new ResourceAmount(Common: 1), sameRound.PlayerTwo.Resources);

        // Round 2: the opponent's level I buildings produce nothing; the player's own still do.
        GameState roundTwo = EndRound(sameRound);
        GameState mine = TestGames.MustApply(_engine, roundTwo, new ActivateCardAction(PlayerId.One, FaceUpFurnace(roundTwo.PlayerOne)));
        GameState suppressed = TestGames.MustApply(_engine, mine, new ActivateCardAction(PlayerId.Two, FaceUpFurnace(mine.PlayerTwo)));
        Assert.Equal(new ResourceAmount(Common: 1), suppressed.PlayerOne.Resources);
        Assert.Equal(new ResourceAmount(Common: 1), suppressed.PlayerTwo.Resources);

        // Round 3: the debuff ran out.
        GameState roundThree = EndRound(suppressed);
        Assert.Empty(roundThree.ActiveEffects);
        GameState restored = TestGames.MustApply(_engine, roundThree, new ActivateCardAction(PlayerId.One, FaceUpFurnace(roundThree.PlayerOne)));
        restored = TestGames.MustApply(_engine, restored, new ActivateCardAction(PlayerId.Two, FaceUpFurnace(restored.PlayerTwo)));
        Assert.Equal(new ResourceAmount(Common: 2), restored.PlayerTwo.Resources);
    }

    [Fact]
    public void DelayedCargo_GoesToTheDiscardPile()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 2));
        (state, Guid cargo) = TestGames.PutInHand(state, PlayerId.One, "delayed cargo");

        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, cargo));

        Assert.Contains(after.PlayerOne.Discard.Cards, card => card.InstanceId == cargo);
        Assert.Single(after.ActiveEffects);
    }

    [Fact]
    public void SetStatus_BlocksTheTargetUntilUpkeep()
    {
        (GameState state, Guid spinner) = FaceUpBuilding(Start(), PlayerId.Two, "lava spinner", BuildingLevel.II);
        TargetSpec oneOpponentBuilding = new TargetSpec(EffectRecipient.Opponent, new TargetFilter(Category: CardCategory.Building), TargetSelection.PlayerChosen, TargetCount.Exactly(1));
        EffectDefinition blizzard = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.ThisRound, new SetStatus(StatusFlags.Blocked), Target: oneOpponentBuilding);
        EventDefinition card = TestDefinitions.Event("blizzard", effects: new[] { blizzard });
        EffectResolver resolver = GameEngineFactory.CreateEffectResolver(TestGames.Catalog(), Array.Empty<ICustomEffect>());

        GameState blocked = resolver.Resolve(state, PlayerId.One, Guid.NewGuid(), card, EffectTrigger.OnPlay, 0, new[] { spinner });
        GameState after = EndRound(blocked);

        Assert.True(blocked.PlayerTwo.FindInPlay(spinner)!.Status.HasFlag(StatusFlags.Blocked));
        Assert.Equal(0, after.PlayerTwo.VictoryPoints);
        Assert.Equal(StatusFlags.None, after.PlayerTwo.FindInPlay(spinner)!.Status);
    }

    [Fact]
    public void ActiveEffect_WindowsFollowTheDuration()
    {
        EffectDefinition thisRound = new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.ThisRound, new SetStatus(StatusFlags.Blocked));
        EffectDefinition nextRound = thisRound with { Duration = EffectDuration.NextOpponentRound };
        EffectDefinition instant = thisRound with { Duration = EffectDuration.Instant };

        ActiveEffect now = ActiveEffect.Start(Guid.NewGuid(), PlayerId.One, thisRound, 3);
        ActiveEffect later = ActiveEffect.Start(Guid.NewGuid(), PlayerId.One, nextRound, 3);

        Assert.True(now.IsActiveIn(3));
        Assert.False(now.IsActiveIn(4));
        Assert.False(later.IsActiveIn(3));
        Assert.True(later.IsActiveIn(4));
        Assert.Throws<ArgumentException>(() => ActiveEffect.Start(Guid.NewGuid(), PlayerId.One, instant, 3));
    }
}
