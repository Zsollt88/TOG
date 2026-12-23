using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Everything an effect handler may read: the state, who controls the source card, and the payload.
// TargetIds are already resolved: the player's picks, or every match for Automatic specs.
public sealed record EffectContext(
    GameState State,
    PlayerId Controller,
    Guid SourceId,
    EffectDefinition Effect,
    int X,
    IReadOnlyList<Guid> TargetIds,
    int ChosenOption = 0)
{
    // Maps "self/opponent" on the card to a real seat.
    public PlayerId Resolve(EffectRecipient recipient)
    {
        if (recipient == EffectRecipient.Opponent)
        {
            return Controller.Opponent();
        }

        return Controller;
    }
}
