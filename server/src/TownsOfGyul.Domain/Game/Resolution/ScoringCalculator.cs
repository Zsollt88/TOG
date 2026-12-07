using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// VP produced at Scoring, passed through the ScoringCalculation hook.
public sealed class ScoringCalculator
{
    private readonly ModifierPipeline<ScoringQuery, int> _pipeline;

    public ScoringCalculator(IEnumerable<IModifierSource<ScoringQuery, int>> sources)
    {
        _pipeline = new ModifierPipeline<ScoringQuery, int>(sources);
    }

    public int Calculate(ScoringQuery query, int printedPoints)
    {
        ArgumentNullException.ThrowIfNull(query);
        int points = _pipeline.Run(query, printedPoints);
        return Math.Max(0, points);
    }
}
