using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class TurnFlowTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    [Fact]
    public void BothKeepingHands_StartsRoundOneWithAnUpkeepDraw()
    {
        GameState state = TestGames.InActivation(_engine);

        Assert.Equal(TurnPhase.Activation, state.Phase);
        Assert.Equal(1, state.Round);
        Assert.Equal(PlayerId.One, state.ActivePlayer);
        Assert.All(state.Players, player => Assert.Equal(7, player.Hand.Count));
    }

    [Fact]
    public void FirstRoundWaitsForBothPlayers()
    {
        GameState state = TestGames.MustApply(_engine, TestGames.NewGame(), new KeepHandAction(PlayerId.Two));

        Assert.Equal(TurnPhase.Setup, state.Phase);
    }

    [Fact]
    public void Mulligan_ThroughTheEngine_MarksThePlayerReady()
    {
        GameState state = TestGames.NewGame();
        Guid[] returned = state.PlayerOne.Hand.Cards.Take(2).Select(card => card.InstanceId).ToArray();

        GameState after = TestGames.MustApply(_engine, state, new MulliganAction(PlayerId.One, returned));

        Assert.True(after.PlayerOne.MulliganUsed);
        Assert.True(after.PlayerOne.IsReady);
        Assert.Equal(6, after.PlayerOne.Hand.Count);
    }

    [Fact]
    public void SetupActionsAfterSetup_AreRejected()
    {
        GameState state = TestGames.InActivation(_engine);

        ActionResult result = _engine.Apply(state, new MulliganAction(PlayerId.One, Array.Empty<Guid>()));

        Assert.False(result.Accepted);
        Assert.Same(state, result.State);
    }

    [Fact]
    public void ActingOutOfTurn_IsRejectedAndChangesNothing()
    {
        GameState state = TestGames.InActivation(_engine);

        ActionResult result = _engine.Apply(state, new PassAction(PlayerId.Two));

        Assert.False(result.Accepted);
        Assert.Same(state, result.State);
    }

    [Fact]
    public void AfterPassing_TheTurnGoesToTheOpponent()
    {
        GameState state = TestGames.InActivation(_engine);

        GameState after = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));

        Assert.True(after.PlayerOne.HasPassed);
        Assert.Equal(PlayerId.Two, after.ActivePlayer);
    }

    [Fact]
    public void PassedPlayer_CanNotActAgainThisRound()
    {
        GameState state = TestGames.InActivation(_engine);
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));

        ActionResult result = _engine.Apply(state, new PassAction(PlayerId.One));

        Assert.False(result.Accepted);
    }

    [Fact]
    public void BothPassing_ScoresAndStartsTheNextRound()
    {
        GameState state = TestGames.InActivation(_engine);
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));

        GameState next = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));

        Assert.Equal(2, next.Round);
        Assert.Equal(TurnPhase.Activation, next.Phase);
        Assert.Equal(PlayerId.One, next.ActivePlayer);
        Assert.All(next.Players, player => Assert.False(player.HasPassed));
        Assert.All(next.Players, player => Assert.Equal(8, player.Hand.Count));
    }

    [Fact]
    public void StartingPlayerTwo_OpensEachRound()
    {
        GameState state = TestGames.InActivation(_engine, startingPlayer: PlayerId.Two);

        Assert.Equal(PlayerId.Two, state.ActivePlayer);
    }

    [Fact]
    public void Upkeep_UntapsCardsAndClearsStatus()
    {
        GameState state = TestGames.InActivation(_engine);
        CardInstance building = state.PlayerOne.Buildings.Buildings[0].Card;
        CardInstance tapped = building with { IsUsed = true, Status = StatusFlags.Blocked };
        state = state.WithPlayer(state.PlayerOne.WithCardInPlay(tapped));

        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));

        CardInstance refreshed = state.PlayerOne.FindInPlay(building.InstanceId)!;
        Assert.False(refreshed.IsUsed);
        Assert.Equal(StatusFlags.None, refreshed.Status);
    }

    [Fact]
    public void EveryAcceptedAction_IsLogged()
    {
        GameState state = TestGames.InActivation(_engine);
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));

        Assert.Equal(3, state.Log.Count);
        Assert.IsType<PassAction>(state.Log[^1]);
    }
}
