using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class BuildingActionTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    private GameState Start()
    {
        return TestGames.InActivation(_engine);
    }

    private static PlacedBuilding FirstFaceDown(Player player, BuildingLevel level)
    {
        return player.Buildings.Buildings.First(building => building.Level == level && !building.Card.IsFaceUp);
    }

    [Fact]
    public void Reveal_PaysTheEscalatingCostAndTurnsFaceUp()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Common: 5));
        PlacedBuilding hidden = FirstFaceDown(state.PlayerOne, BuildingLevel.I);

        GameState after = TestGames.MustApply(_engine, state, new RevealBuildingAction(PlayerId.One, hidden.Card.InstanceId));

        // Three level I buildings were face-up, so the price is 1 + 3 = 4 common.
        Assert.Equal(new ResourceAmount(Common: 1), after.PlayerOne.Resources);
        Assert.True(after.PlayerOne.Buildings.Get(hidden.Card.InstanceId).Card.IsFaceUp);
        Assert.Equal(PlayerId.Two, after.ActivePlayer);
    }

    [Fact]
    public void Reveal_WithoutEnoughResources_IsRejectedAndChangesNothing()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Common: 3));
        PlacedBuilding hidden = FirstFaceDown(state.PlayerOne, BuildingLevel.I);

        ActionResult result = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, hidden.Card.InstanceId));

        Assert.False(result.Accepted);
        Assert.Same(state, result.State);
    }

    [Fact]
    public void RevealingAFaceUpBuilding_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Common: 9));
        PlacedBuilding shown = state.PlayerOne.Buildings.Buildings.First(building => building.Card.IsFaceUp);

        ActionResult result = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, shown.Card.InstanceId));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void RevealingTheOpponentsBuilding_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Common: 9));
        PlacedBuilding theirs = FirstFaceDown(state.PlayerTwo, BuildingLevel.I);

        ActionResult result = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, theirs.Card.InstanceId));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void RevealOutOfTurn_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.Two, new ResourceAmount(Common: 9));
        PlacedBuilding hidden = FirstFaceDown(state.PlayerTwo, BuildingLevel.I);

        ActionResult result = _engine.Apply(state, new RevealBuildingAction(PlayerId.Two, hidden.Card.InstanceId));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void AddBuilding_PaysGoldAndEntersFaceDown()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 2));
        (state, Guid cardId) = TestGames.PutInHand(state, PlayerId.One, "workshop");

        GameState after = TestGames.MustApply(_engine, state, new AddOrReplaceBuildingAction(PlayerId.One, cardId));

        Assert.Equal(new ResourceAmount(Gold: 1), after.PlayerOne.Resources);
        Assert.False(after.PlayerOne.Hand.Contains(cardId));
        Assert.Equal(7, after.PlayerOne.Buildings.CountAtLevel(BuildingLevel.I));
        Assert.False(after.PlayerOne.Buildings.Get(cardId).Card.IsFaceUp);
    }

    [Fact]
    public void AddBuilding_WhenTheLevelIsFull_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 9));
        (state, Guid cardId) = TestGames.PutInHand(state, PlayerId.One, "forge");

        ActionResult result = _engine.Apply(state, new AddOrReplaceBuildingAction(PlayerId.One, cardId));

        Assert.False(result.Accepted);
        Assert.Contains("full", result.RejectionReason);
    }

    [Fact]
    public void ReplaceBuilding_PaysGoldAndDiscardsTheOldOne()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 6));
        (state, Guid cardId) = TestGames.PutInHand(state, PlayerId.One, "forge");
        PlacedBuilding old = state.PlayerOne.Buildings.Buildings.Single(building => building.Level == BuildingLevel.III);

        GameState after = TestGames.MustApply(_engine, state, new AddOrReplaceBuildingAction(PlayerId.One, cardId, old.Card.InstanceId));

        Assert.True(after.PlayerOne.Resources.IsEmpty);
        Assert.True(after.PlayerOne.Buildings.Contains(cardId));
        Assert.False(after.PlayerOne.Buildings.Contains(old.Card.InstanceId));
        Assert.Contains(after.PlayerOne.Discard.Cards, card => card.InstanceId == old.Card.InstanceId);
    }

    [Fact]
    public void ReplaceWithADifferentLevel_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 9));
        (state, Guid cardId) = TestGames.PutInHand(state, PlayerId.One, "workshop");
        PlacedBuilding levelTwo = state.PlayerOne.Buildings.Buildings.First(building => building.Level == BuildingLevel.II);

        ActionResult result = _engine.Apply(state, new AddOrReplaceBuildingAction(PlayerId.One, cardId, levelTwo.Card.InstanceId));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void AddingAPersonAsABuilding_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 9));
        Guid miner = state.PlayerOne.Hand.Cards[0].InstanceId;

        ActionResult result = _engine.Apply(state, new AddOrReplaceBuildingAction(PlayerId.One, miner));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void AddWithoutGold_IsRejected()
    {
        (GameState state, Guid cardId) = TestGames.PutInHand(Start(), PlayerId.One, "workshop");

        ActionResult result = _engine.Apply(state, new AddOrReplaceBuildingAction(PlayerId.One, cardId));

        Assert.False(result.Accepted);
        Assert.Same(state, result.State);
    }

    [Fact]
    public void Reveal_WithMissingPrerequisites_IsRejected()
    {
        GameState state = TestGames.GiveResources(Start(), PlayerId.One, new ResourceAmount(Gold: 9, Common: 9, Rare: 9));
        (state, Guid deepWorld) = TestGames.PutInHand(state, PlayerId.One, "deep world");
        PlacedBuilding forge = state.PlayerOne.Buildings.Buildings.Single(building => building.Level == BuildingLevel.III);
        state = TestGames.MustApply(_engine, state, new AddOrReplaceBuildingAction(PlayerId.One, deepWorld, forge.Card.InstanceId));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));
        state = TestGames.PutInTownsfolk(state, PlayerId.One, "chief engineer");

        ActionResult oneEngineer = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, deepWorld));
        GameState twoEngineers = TestGames.PutInTownsfolk(state, PlayerId.One, "chief engineer");
        ActionResult accepted = _engine.Apply(twoEngineers, new RevealBuildingAction(PlayerId.One, deepWorld));

        Assert.False(oneEngineer.Accepted);
        Assert.True(accepted.Accepted, accepted.RejectionReason);
    }
}
