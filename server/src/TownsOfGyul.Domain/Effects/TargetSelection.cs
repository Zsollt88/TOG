namespace TownsOfGyul.Domain.Effects;

// Who decides which cards an effect touches.
public enum TargetSelection
{
    // The engine finds every matching card when the effect resolves ("all of your Hunters").
    Automatic,

    // The player names the cards in the action payload; the engine only validates them.
    PlayerChosen
}
