using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Contracts.Games;

// One seat's view of a game: hidden information of the other seat is already removed.
// Viewer is null for a spectator, who sees neither hand.
public sealed record GameView(
    Guid GameId,
    PlayerId? Viewer,
    int Round,
    TurnPhase Phase,
    PlayerId StartingPlayer,
    PlayerId ActivePlayer,
    OutcomeView? Outcome,
    IReadOnlyList<PlayerView> Players);

public sealed record OutcomeView(PlayerId? Winner, GameEndReason Reason, bool IsDraw);

// Hand is null unless this is the viewer's own seat; HandCount is always public.
public sealed record PlayerView(
    PlayerId Id,
    string TownId,
    ResourceView Resources,
    int VictoryPoints,
    int DeckCount,
    int HandCount,
    IReadOnlyList<CardView>? Hand,
    IReadOnlyList<CardView> Discard,
    IReadOnlyList<BuildingView> Buildings,
    IReadOnlyList<CardView> Townsfolk,
    bool HasPassed,
    bool MulliganUsed,
    bool IsReady);

public sealed record ResourceView(int Gold, int Common, int Rare);

public sealed record CardView(Guid InstanceId, string DefinitionId, bool IsUsed, bool IsBlocked);

// DefinitionId is null for an opponent's face-down building; its slot level stays public.
public sealed record BuildingView(Guid InstanceId, string? DefinitionId, BuildingLevel Level, bool IsFaceUp, bool IsUsed, bool IsBlocked);
