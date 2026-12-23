using System.Text.Json.Serialization;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Rules;

// Seed form of an EffectAction; "type" names the verb. One subtype per Domain verb.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type", UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization)]
[JsonDerivedType(typeof(GainResourceEntry), "GainResource")]
[JsonDerivedType(typeof(GainVictoryPointsEntry), "GainVictoryPoints")]
[JsonDerivedType(typeof(GainVictoryPointsPerCardEntry), "GainVictoryPointsPerCard")]
[JsonDerivedType(typeof(GainTargetProductionEntry), "GainTargetProduction")]
[JsonDerivedType(typeof(ModifyProductionEntry), "ModifyProduction")]
[JsonDerivedType(typeof(ModifyCostEntry), "ModifyCost")]
[JsonDerivedType(typeof(SetStatusEntry), "SetStatus")]
[JsonDerivedType(typeof(CustomEffectEntry), "Custom")]
public abstract record ActionEntry;

public sealed record GainResourceEntry(ResourceText Amount, EffectRecipient Recipient = EffectRecipient.Self) : ActionEntry;

public sealed record GainVictoryPointsEntry(int Amount, EffectRecipient Recipient = EffectRecipient.Self) : ActionEntry;

public sealed record GainVictoryPointsPerCardEntry(
    int PerCard,
    FilterEntry Filter,
    EffectRecipient CountedOwner = EffectRecipient.Self,
    EffectRecipient Recipient = EffectRecipient.Self) : ActionEntry;

public sealed record GainTargetProductionEntry(EffectRecipient Recipient = EffectRecipient.Self) : ActionEntry;

public sealed record ModifyProductionEntry(
    EffectRecipient Owner,
    FilterEntry Filter,
    ProductionModification Modification,
    int Amount = 0) : ActionEntry;

public sealed record ModifyCostEntry(int ReductionPerX = 1, int FlatReduction = 0) : ActionEntry;

public sealed record SetStatusEntry(StatusFlags Status) : ActionEntry;

public sealed record CustomEffectEntry(string CustomEffectId) : ActionEntry;
