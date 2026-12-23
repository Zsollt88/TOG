namespace TownsOfGyul.Domain.Effects;

// How long an effect's result lasts.
public enum EffectDuration
{
    // Happens once and is done, e.g. "gain 3 rare".
    Instant,

    // Lasts until the next Upkeep.
    ThisRound,

    // Lasts through the opponent's next round, e.g. Delayed cargo.
    NextOpponentRound,

    // Lasts as long as the source card stays in play.
    WhileInPlay
}
