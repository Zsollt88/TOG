namespace TownsOfGyul.Domain.Game.Actions;

// An action taken on your turn in the Activation phase; the turn passes on afterwards.
public abstract record ActivationAction(PlayerId Player) : GameAction(Player);
