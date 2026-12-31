namespace TownsOfGyul.Domain.Cards;

// Temporary card conditions; Blocked means no VP and not active until the next Upkeep (rules question 3).
[Flags]
public enum StatusFlags
{
    None = 0,
    Blocked = 1
}
