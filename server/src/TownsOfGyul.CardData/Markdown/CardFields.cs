namespace TownsOfGyul.CardData.Markdown;

// The canonical field names (Cards/CLAUDE.md); anything else is drift and is rejected.
public static class CardFields
{
    public const string Level = "Level";
    public const string Faction = "Faction";
    public const string Ability = "Ability";
    public const string Produce = "Produce";
    public const string CapacityCost = "Capacity cost";
    public const string Gold = "Gold";
    public const string Common = "Common resource";
    public const string Rare = "Rare resource";

    private static readonly HashSet<string> Known = new HashSet<string>(StringComparer.Ordinal)
    {
        Level,
        Faction,
        Ability,
        Produce,
        CapacityCost,
        Gold,
        Common,
        Rare
    };

    public static bool IsKnown(string field)
    {
        return Known.Contains(field);
    }
}
