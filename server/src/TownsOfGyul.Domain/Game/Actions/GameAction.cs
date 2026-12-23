namespace TownsOfGyul.Domain.Game.Actions;

// A player's request to change the game (Command); accepted ones are kept in the log.
public abstract record GameAction(PlayerId Player);
