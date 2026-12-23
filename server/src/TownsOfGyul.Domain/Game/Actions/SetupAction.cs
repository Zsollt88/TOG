namespace TownsOfGyul.Domain.Game.Actions;

// An action taken before the first round, in any order by either player.
public abstract record SetupAction(PlayerId Player) : GameAction(Player);
