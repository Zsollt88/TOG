namespace TownsOfGyul.Domain.Game.Resolution;

// The ScoringCalculation hook's question: how much VP does this source give right now?
public sealed record ScoringQuery(GameState State, PlayerId Owner, Guid SourceId);
