using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Costs;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class TargetingTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    private GameState Start()
    {
        return TestGames.InActivation(_engine);
    }

    private static (GameState State, Guid Id) FaceUpBuilding(GameState state, PlayerId id, string definitionId, BuildingLevel level)
    {
        Player player = state.GetPlayer(id);
        PlacedBuilding old = player.Buildings.Buildings.Last(building => building.Level == level && !building.Card.IsFaceUp);
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Building) with { IsFaceUp = true };
        Player changed = player with { Buildings = player.Buildings.Replace(old.Card.InstanceId, new PlacedBuilding(card, level)) };
        return (state.WithPlayer(changed), card.InstanceId);
    }

    private static Guid FaceUpFurnace(Player player)
    {
        return player.Buildings.Buildings.First(building => building.Card.IsFaceUp && building.Card.DefinitionId == "furnace").Card.InstanceId;
    }

    private static Guid FaceDown(Player player, BuildingLevel level)
    {
        return player.Buildings.Buildings.First(building => building.Level == level && !building.Card.IsFaceUp).Card.InstanceId;
    }

    [Fact]
    public void TradingBurrow_CopiesTheTargetsProductionAndGivesTheOpponentOneVp()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);
        Guid theirFurnace = FaceUpFurnace(state.PlayerTwo);

        GameState after = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: new[] { theirFurnace }));

        Assert.Equal(new ResourceAmount(Common: 1), after.PlayerOne.Resources);
        Assert.Equal(1, after.PlayerTwo.VictoryPoints);
        Assert.Equal(0, after.PlayerOne.VictoryPoints);

        // The opponent's building is not tapped by being copied.
        Assert.False(after.PlayerTwo.FindInPlay(theirFurnace)!.IsUsed);
    }

    [Fact]
    public void TradingBurrow_WithoutATarget_IsRejected()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void TradingBurrow_TargetingOwnBuilding_IsRejected()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: new[] { FaceUpFurnace(state.PlayerOne) }));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void TradingBurrow_TargetingAFaceDownBuilding_IsRejected()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: new[] { FaceDown(state.PlayerTwo, BuildingLevel.I) }));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void TradingBurrow_WithTooManyOrDuplicateTargets_IsRejected()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);
        Guid[] faceUp = state.PlayerTwo.Buildings.Buildings.Where(building => building.Card.IsFaceUp).Select(building => building.Card.InstanceId).ToArray();

        ActionResult twoTargets = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: faceUp.Take(2).ToArray()));
        ActionResult duplicate = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: new[] { faceUp[0], faceUp[0] }));

        Assert.False(twoTargets.Accepted);
        Assert.False(duplicate.Accepted);
    }

    [Fact]
    public void TradingBurrow_WithNoLegalTarget_CanNotBeActivated()
    {
        (GameState state, Guid burrow) = FaceUpBuilding(Start(), PlayerId.One, "trading burrow", BuildingLevel.II);
        Player opponent = state.PlayerTwo;
        BuildingZone allHidden = opponent.Buildings.MapCards(card => card with { IsFaceUp = false });
        state = state.WithPlayer(opponent with { Buildings = allHidden });

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, burrow, TargetIds: Array.Empty<Guid>()));

        Assert.False(result.Accepted);
        Assert.Contains("not enough legal targets", result.RejectionReason);
    }

    [Fact]
    public void Engineer_XLowersTheSelectedBuildingsRevealCost()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "engineer", 1);
        Guid engineer = state.PlayerOne.Townsfolk.Entries.Single().Card.InstanceId;
        Guid hiddenLevelTwo = FaceDown(state.PlayerOne, BuildingLevel.II);
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1, Common: 1));

        // Pay X = 1 gold: the level II reveal (1 gold + 1 common) loses its gold.
        state = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, engineer, X: 1, TargetIds: new[] { hiddenLevelTwo }));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));
        GameState after = TestGames.MustApply(_engine, state, new RevealBuildingAction(PlayerId.One, hiddenLevelTwo));

        Assert.True(after.PlayerOne.Resources.IsEmpty);
        Assert.True(after.PlayerOne.FindInPlay(hiddenLevelTwo)!.IsFaceUp);
    }

    [Fact]
    public void Engineer_DiscountOnlyAppliesToTheSelectedBuilding()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "engineer", 1);
        Guid engineer = state.PlayerOne.Townsfolk.Entries.Single().Card.InstanceId;
        Guid[] hidden = state.PlayerOne.Buildings.Buildings.Where(building => building.Level == BuildingLevel.II).Select(building => building.Card.InstanceId).ToArray();
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1, Common: 1));
        state = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, engineer, X: 1, TargetIds: new[] { hidden[0] }));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));

        ActionResult other = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, hidden[1]));

        Assert.False(other.Accepted);
    }

    [Fact]
    public void Engineer_DiscountExpiresAtTheNextUpkeep()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "engineer", 1);
        Guid engineer = state.PlayerOne.Townsfolk.Entries.Single().Card.InstanceId;
        Guid hiddenLevelTwo = FaceDown(state.PlayerOne, BuildingLevel.II);
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1));
        state = TestGames.MustApply(_engine, state, new ActivateCardAction(PlayerId.One, engineer, X: 1, TargetIds: new[] { hiddenLevelTwo }));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Common: 1));

        ActionResult result = _engine.Apply(state, new RevealBuildingAction(PlayerId.One, hiddenLevelTwo));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void Engineer_TargetingAFaceUpBuilding_IsRejected()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "engineer", 1);
        Guid engineer = state.PlayerOne.Townsfolk.Entries.Single().Card.InstanceId;
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1));

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, engineer, X: 1, TargetIds: new[] { FaceUpFurnace(state.PlayerOne) }));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void Engineer_CanNotPayMoreXThanItHas()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "engineer", 1);
        Guid engineer = state.PlayerOne.Townsfolk.Entries.Single().Card.InstanceId;
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 1));

        ActionResult result = _engine.Apply(state, new ActivateCardAction(PlayerId.One, engineer, X: 2, TargetIds: new[] { FaceDown(state.PlayerOne, BuildingLevel.II) }));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void AutomaticTargets_RejectPicksAndFindEveryMatch()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.One, "hunter", 1);
        state = TestGames.PutInTownsfolk(state, PlayerId.One, "hunter", 1);
        (state, Guid call) = TestGames.PutInHand(state, PlayerId.One, "hunters call");
        Guid oneHunter = state.PlayerOne.Townsfolk.Entries[0].Card.InstanceId;

        ActionResult withPicks = _engine.Apply(state, new PlayCardAction(PlayerId.One, call, TargetIds: new[] { oneHunter }));
        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, call));

        Assert.False(withPicks.Accepted);
        Assert.All(after.PlayerOne.Townsfolk.Entries.Where(entry => entry.Card.DefinitionId == "hunter"), entry => Assert.Equal(StatusFlags.Blocked, entry.Card.Status));
    }

    [Fact]
    public void EqualsXTargets_NeedExactlyXPicks()
    {
        GameState state = TestGames.PutInTownsfolk(Start(), PlayerId.Two, "miner", 1);
        state = TestGames.PutInTownsfolk(state, PlayerId.Two, "miner", 1);
        Guid[] theirs = state.PlayerTwo.Townsfolk.Entries.Select(entry => entry.Card.InstanceId).ToArray();
        state = TestGames.GiveResources(state, PlayerId.One, new ResourceAmount(Gold: 2));
        (state, Guid strike) = TestGames.PutInHand(state, PlayerId.One, "strike");

        ActionResult tooFew = _engine.Apply(state, new PlayCardAction(PlayerId.One, strike, X: 2, TargetIds: theirs.Take(1).ToArray()));
        GameState after = TestGames.MustApply(_engine, state, new PlayCardAction(PlayerId.One, strike, X: 2, TargetIds: theirs));

        Assert.False(tooFew.Accepted);
        Assert.Equal(StatusFlags.Blocked, after.PlayerTwo.Townsfolk.Entries[0].Card.Status);
        Assert.True(after.PlayerOne.Resources.IsEmpty);
    }

    [Fact]
    public void CostReduction_TakesGoldFirstThenCommonThenRare()
    {
        CostReduction reduction = new CostReduction(4);

        ResourceAmount reduced = reduction.Modify(null!, new ResourceAmount(Gold: 2, Common: 2, Rare: 2));

        Assert.Equal(new ResourceAmount(Rare: 2), reduced);
    }
}
