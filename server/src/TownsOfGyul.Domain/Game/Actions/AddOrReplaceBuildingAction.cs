namespace TownsOfGyul.Domain.Game.Actions;

// Puts a building from hand into the zone; with ReplacedBuildingId it swaps out a same-level one.
public sealed record AddOrReplaceBuildingAction(PlayerId Player, Guid HandCardId, Guid? ReplacedBuildingId = null) : ActivationAction(Player);
