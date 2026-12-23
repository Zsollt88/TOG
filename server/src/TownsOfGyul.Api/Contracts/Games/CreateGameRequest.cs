using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Contracts.Games;

// Body of POST /api/games. Seed is optional; a fixed seed replays the same shuffle.
public sealed record CreateGameRequest(
    PlayerSetupRequest PlayerOne,
    PlayerSetupRequest PlayerTwo,
    PlayerId StartingPlayer = PlayerId.One,
    int? Seed = null);

// A town plus, optionally, a hand-built starting zone and deck.
// Leave both lists out to play the town's ready-made preset.
public sealed record PlayerSetupRequest(
    string TownId,
    IReadOnlyList<StarterBuildingRequest>? StarterBuildings = null,
    IReadOnlyList<string>? Deck = null);

public sealed record StarterBuildingRequest(string CardId, bool FaceUp);
