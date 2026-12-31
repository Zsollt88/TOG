using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Pays out the running "+VP this Scoring" effects, card by card, so a Blocked card gives nothing.
public sealed class TimedScoring
{
    private readonly TargetResolver _targets;
    private readonly ScoringCalculator _scoring;

    public TimedScoring(TargetResolver targets, ScoringCalculator scoring)
    {
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(scoring);
        _targets = targets;
        _scoring = scoring;
    }

    public GameState Score(GameState state, PlayerId controller)
    {
        ArgumentNullException.ThrowIfNull(state);
        Player player = state.GetPlayer(controller);
        int points = 0;
        foreach (ActiveEffect active in state.ActiveEffects)
        {
            bool isRunning = active.Controller == controller && active.IsActiveIn(state.Round);
            if (isRunning && active.Effect.Action is BonusVictoryPoints bonus)
            {
                points += PointsFrom(state, player, active, bonus);
            }
        }

        return state.WithPlayer(player with { VictoryPoints = player.VictoryPoints + points });
    }

    private int PointsFrom(GameState state, Player player, ActiveEffect active, BonusVictoryPoints bonus)
    {
        int points = 0;

        // Automatic targets are found now, so a furnace revealed later in the round counts too.
        foreach (Guid cardId in _targets.Resolve(state, player.Id, active.Effect, active.TargetIds))
        {
            // A picked building may have been replaced since.
            if (player.FindInPlay(cardId) is null)
            {
                continue;
            }

            points += _scoring.Calculate(new ScoringQuery(state, player.Id, cardId), bonus.PointsPerCard);
        }

        return points;
    }
}
