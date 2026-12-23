namespace TownsOfGyul.CardData.Markdown;

// A card's id is its printed name in lower case, e.g. "Trading burrow" -> "trading burrow".
public static class CardIds
{
    public static string FromName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim().ToLowerInvariant();
    }
}
