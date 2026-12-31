namespace TownsOfGyul.Domain.Effects;

public enum TargetCountKind
{
    Exactly,
    EqualsX,
    All,

    // Zero up to N picks, so an optional boost never locks the card (Sailor).
    UpTo
}
