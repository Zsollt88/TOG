using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Shared VP steps for every VP-giving effect handler.
public static class VictoryPointRules
{
    public static int ThroughScoringHook(ScoringCalculator scoring, EffectContext context, int printedPoints)
    {
        if (context.Effect.Trigger != EffectTrigger.OnScoring)
        {
            return printedPoints;
        }

        ScoringQuery query = new ScoringQuery(context.State, context.Controller, context.SourceId);
        return scoring.Calculate(query, printedPoints);
    }

    public static GameState Give(EffectContext context, EffectRecipient recipient, int points)
    {
        Player receiver = context.State.GetPlayer(context.Resolve(recipient));
        Player scored = receiver with { VictoryPoints = receiver.VictoryPoints + points };
        return context.State.WithPlayer(scored);
    }
}
