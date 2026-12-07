namespace TownsOfGyul.Domain.Game.Actions;

// Keeps the opening hand without a mulligan.
public sealed record KeepHandAction(PlayerId Player) : SetupAction(Player);
