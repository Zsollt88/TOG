namespace TownsOfGyul.Api.Contracts.Games;

// Body of a 201 from POST /api/games; the Location header points at the game.
public sealed record GameCreatedResponse(Guid GameId);
