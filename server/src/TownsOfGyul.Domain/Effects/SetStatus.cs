using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// Puts a status (e.g. Blocked) on the targeted cards until the next Upkeep.
public sealed record SetStatus(StatusFlags Status) : EffectAction;
