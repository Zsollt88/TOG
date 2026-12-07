namespace TownsOfGyul.Domain.Game.Actions;

// D2: the passing player is out for the rest of the round.
public sealed record PassAction(PlayerId Player) : ActivationAction(Player);
