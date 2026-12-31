using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Options;

namespace TownsOfGyul.CardData.Tests.Support;

// Plays both seats with random offered options, random X, picks and choices.
// It passes only when nothing else is possible, so games are busy and most cards get used.
public sealed class RandomBot
{
    private const int StepLimit = 5000;

    private readonly GameEngine _engine;
    private readonly ActionOptionsQuery _options;
    private readonly Random _random;

    public RandomBot(GameEngine engine, ActionOptionsQuery options, int seed)
    {
        _engine = engine;
        _options = options;
        _random = new Random(seed);
    }

    // Called with the state before each action.
    public Action<GameState, GameAction>? OnAction { get; init; }

    public GameState PlayToTheEnd(GameState start)
    {
        GameState state = start;
        for (int step = 0; step < StepLimit; step++)
        {
            if (state.IsOver)
            {
                return state;
            }

            GameAction action = Choose(state);
            OnAction?.Invoke(state, action);
            ActionResult result = _engine.Apply(state, action);
            Assert.True(result.Accepted, $"{action} was offered but refused: {result.RejectionReason}");
            state = result.State;
        }

        throw new InvalidOperationException("The game did not end.");
    }

    private GameAction Choose(GameState state)
    {
        PlayerId seat = SeatToAct(state);
        ActionOption[] available = _options.For(state, seat).Where(option => option.IsAvailable).ToArray();
        ActionOption[] busy = available.Where(option => option.Kind != ActionKind.Pass && option.Kind != ActionKind.Mulligan).ToArray();
        if (busy.Length == 0)
        {
            return new PassAction(seat);
        }

        return ToAction(seat, busy[_random.Next(busy.Length)]);
    }

    private static PlayerId SeatToAct(GameState state)
    {
        if (state.Phase == TurnPhase.Setup)
        {
            return state.Players.First(player => !player.IsReady).Id;
        }

        return state.ActivePlayer;
    }

    private GameAction ToAction(PlayerId seat, ActionOption option)
    {
        int x = _random.Next(option.MaxX + 1);
        Guid[] picks = Picks(option.Targets, x);
        switch (option.Kind)
        {
            case ActionKind.Activate:
                return new ActivateCardAction(seat, option.CardId!.Value, _random.Next(Math.Max(1, option.ProductionOptionCount)), x, picks);
            case ActionKind.Play:
                return new PlayCardAction(seat, option.CardId!.Value, x, picks, _random.Next(Math.Max(1, option.ResourceChoices.Count)));
            default:
                return option.Probe;
        }
    }

    private Guid[] Picks(TargetChoice? targets, int x)
    {
        if (targets is null)
        {
            return Array.Empty<Guid>();
        }

        int count = targets.Count;
        if (targets.CountKind == TargetCountKind.EqualsX)
        {
            count = x;
        }

        if (targets.CountKind == TargetCountKind.UpTo)
        {
            count = _random.Next(targets.Count + 1);
        }

        return targets.LegalTargetIds.OrderBy(_ => _random.Next()).Take(count).ToArray();
    }
}
