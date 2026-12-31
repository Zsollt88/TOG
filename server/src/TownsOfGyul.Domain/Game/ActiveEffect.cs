using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game;

// A timed effect still running after its card left play; active from FirstRound to LastRound.
// It remembers the picked targets and X, e.g. which building Engineer made cheaper.
public sealed record ActiveEffect(
    Guid SourceId,
    PlayerId Controller,
    EffectDefinition Effect,
    int FirstRound,
    int LastRound,
    IReadOnlyList<Guid> TargetIds,
    int X,
    int ChosenOption = 0)
{
    public bool IsActiveIn(int round)
    {
        return round >= FirstRound && round <= LastRound;
    }

    // ThisRound lasts until the next Upkeep; NextOpponentRound covers the whole next round.
    public static ActiveEffect Start(Guid sourceId, PlayerId controller, EffectDefinition effect, int currentRound, IReadOnlyList<Guid>? targetIds = null, int x = 0, int chosenOption = 0)
    {
        ArgumentNullException.ThrowIfNull(effect);
        IReadOnlyList<Guid> targets = (targetIds ?? Array.Empty<Guid>()).ToArray();
        switch (effect.Duration)
        {
            case EffectDuration.ThisRound:
                return new ActiveEffect(sourceId, controller, effect, currentRound, currentRound, targets, x, chosenOption);
            case EffectDuration.NextOpponentRound:
                return new ActiveEffect(sourceId, controller, effect, currentRound + 1, currentRound + 1, targets, x, chosenOption);
            default:
                throw new ArgumentException($"A {effect.Duration} effect is not timed.", nameof(effect));
        }
    }
}
