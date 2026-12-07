namespace TownsOfGyul.Domain.Cards;

// Temporary card conditions; the meaning of Blocked awaits the ruling in CLAUDE.md question 3.
[Flags]
public enum StatusFlags
{
    None = 0,
    Blocked = 1
}
