namespace TownsOfGyul.Domain.Effects;

// When an effect fires.
public enum EffectTrigger
{
    // When the card is played from hand (persons and events).
    OnPlay,

    // When the card is activated (tapped) in the Activation phase.
    OnActivate,

    // In every Scoring phase while the card is in play.
    OnScoring,

    // Always on: a modifier applied whenever its hook is asked.
    Continuous
}
