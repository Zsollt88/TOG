namespace TownsOfGyul.Domain.Game.Options;

// One kind per action a player can take; mirrors the GameAction records.
public enum ActionKind
{
    KeepHand,
    Mulligan,
    Pass,
    Activate,
    Reveal,
    Place,
    Play
}
