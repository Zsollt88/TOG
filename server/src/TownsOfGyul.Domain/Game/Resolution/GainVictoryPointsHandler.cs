using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// VP gained at Scoring flows through the ScoringCalculation hook; other VP is immediate.
public sealed class GainVictoryPointsHandler : EffectActionHandler<GainVictoryPoints>
{
    private readonly ScoringCalculator _scoring;

    public GainVictoryPointsHandler(ScoringCalculator scoring)
    {
        ArgumentNullException.ThrowIfNull(scoring);
        _scoring = scoring;
    }

    protected override GameState Apply(EffectContext context, GainVictoryPoints action)
    {
        int points = VictoryPointRules.ThroughScoringHook(_scoring, context, action.Amount);
        return VictoryPointRules.Give(context, action.Recipient, points);
    }
}
