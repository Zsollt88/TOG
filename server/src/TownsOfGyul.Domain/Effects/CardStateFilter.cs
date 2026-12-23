namespace TownsOfGyul.Domain.Effects;

// Which state a matching card must be in.
public enum CardStateFilter
{
    Any,

    // Face-up and not Blocked (rules question 3).
    Active,

    Used,

    Unused
}
