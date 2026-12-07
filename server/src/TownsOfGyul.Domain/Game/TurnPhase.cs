namespace TownsOfGyul.Domain.Game;

// Setup is the mulligan step; Upkeep and Scoring run automatically between rounds.
public enum TurnPhase
{
    Setup,
    Upkeep,
    Activation,
    Scoring,
    GameOver
}
