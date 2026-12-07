using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game;

// A timed effect still running after its card left play; active from FirstRound to LastRound.
public sealed record ActiveEffect(
    Guid SourceId,
    PlayerId Controller,
    EffectDefinition Effect,
    int FirstRound,
    int LastRound)
{
    public bool IsActiveIn(int round)
    {
        return round >= FirstRound && round <= LastRound;
    }

    // ThisRound lasts until the next Upkeep; NextOpponentRound covers the whole next round.
    public static ActiveEffect Start(Guid sourceId, PlayerId controller, EffectDefinition effect, int currentRound)
    {
        ArgumentNullException.ThrowIfNull(effect);
        switch (effect.Duration)
        {
            case EffectDuration.ThisRound:
                return new ActiveEffect(sourceId, controller, effect, currentRound, currentRound);
            case EffectDuration.NextOpponentRound:
                return new ActiveEffect(sourceId, controller, effect, currentRound + 1, currentRound + 1);
            default:
                throw new ArgumentException($"A {effect.Duration} effect is not timed.", nameof(effect));
        }
    }
}
