namespace TownsOfGyul.Domain.Game.Actions;

// "Construct a building": pay its reveal cost and turn it face-up.
public sealed record RevealBuildingAction(PlayerId Player, Guid BuildingId) : ActivationAction(Player);
