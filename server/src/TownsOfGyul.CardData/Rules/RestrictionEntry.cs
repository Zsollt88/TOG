using System.Text.Json.Serialization;

namespace TownsOfGyul.CardData.Rules;

// Seed form of a PlayRestriction; "type" names the kind.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(MaxCopiesInPlayEntry), "MaxCopiesInPlay")]
[JsonDerivedType(typeof(RequiresInPlayEntry), "RequiresInPlay")]
public abstract record RestrictionEntry;

public sealed record MaxCopiesInPlayEntry(int Limit) : RestrictionEntry;

public sealed record RequiresInPlayEntry(FilterEntry Filter) : RestrictionEntry;
