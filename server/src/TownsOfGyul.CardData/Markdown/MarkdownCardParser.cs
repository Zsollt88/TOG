using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Markdown;

// Turns raw blocks into printed card text for one town and one card category.
public static class MarkdownCardParser
{
    private const string NoAbility = "-";

    public static IReadOnlyList<CardText> Parse(string markdown, string? townId, CardCategory category, string sourceName)
    {
        IReadOnlyList<RawCard> rawCards = RawCardReader.Read(markdown, sourceName);
        List<CardText> cards = new List<CardText>();
        foreach (RawCard raw in rawCards)
        {
            cards.Add(ToCardText(raw, townId, category, sourceName));
        }

        return cards;
    }

    private static CardText ToCardText(RawCard raw, string? townId, CardCategory category, string sourceName)
    {
        string where = $"{sourceName}: '{raw.Name}'";
        BuildingLevel? level = null;
        int? capacity = null;
        CostText? cost = null;

        if (category == CardCategory.Building)
        {
            level = ParseLevel(Require(raw, CardFields.Level, where), where);
            RejectCost(raw, where);
        }
        else
        {
            cost = ParseCost(raw, where);
        }

        if (category == CardCategory.Person)
        {
            capacity = ParseCapacity(Require(raw, CardFields.CapacityCost, where), where);
        }

        return new CardText(
            CardIds.FromName(raw.Name),
            raw.Name,
            townId,
            category,
            ParseFaction(raw.Find(CardFields.Faction), where),
            level,
            capacity,
            cost,
            ResourceTextParser.ParseProduction(raw.Find(CardFields.Produce), raw.Name),
            ParseAbility(raw.Find(CardFields.Ability)));
    }

    private static string Require(RawCard raw, string field, string where)
    {
        string? value = raw.Find(field);
        if (value is null)
        {
            throw new CardParseException($"{where} is missing '{field}'.");
        }

        return value;
    }

    private static BuildingLevel ParseLevel(string text, string where)
    {
        switch (text)
        {
            case "I":
                return BuildingLevel.I;
            case "II":
                return BuildingLevel.II;
            case "III":
                return BuildingLevel.III;
            default:
                throw new CardParseException($"{where} has an unknown level '{text}'.");
        }
    }

    // Building costs are computed from game state (PLAN.md 3.2), so printing one is an error.
    private static void RejectCost(RawCard raw, string where)
    {
        bool hasCost = raw.Find(CardFields.Gold) is not null
            || raw.Find(CardFields.Common) is not null
            || raw.Find(CardFields.Rare) is not null;
        if (hasCost)
        {
            throw new CardParseException($"{where} is a building, so it can't print a cost.");
        }
    }

    private static CostText ParseCost(RawCard raw, string where)
    {
        ResourceKind? variable = null;
        int gold = ParseCostField(raw, CardFields.Gold, ResourceKind.Gold, ref variable, where);
        int common = ParseCostField(raw, CardFields.Common, ResourceKind.Common, ref variable, where);
        int rare = ParseCostField(raw, CardFields.Rare, ResourceKind.Rare, ref variable, where);
        return new CostText(gold, common, rare, variable);
    }

    private static int ParseCostField(RawCard raw, string field, ResourceKind kind, ref ResourceKind? variable, string where)
    {
        string? text = raw.Find(field);
        if (text is null)
        {
            return 0;
        }

        if (!ResourceTextParser.TryParseCostValue(text, out int amount, out bool isVariable))
        {
            throw new CardParseException($"{where} has an unreadable '{field}' cost '{text}'.");
        }

        if (isVariable)
        {
            if (variable is not null)
            {
                throw new CardParseException($"{where} has more than one X cost.");
            }

            variable = kind;
        }

        return amount;
    }

    private static int ParseCapacity(string text, string where)
    {
        if (!int.TryParse(text, out int capacity) || capacity < 0)
        {
            throw new CardParseException($"{where} has an unreadable capacity cost '{text}'.");
        }

        return capacity;
    }

    private static Faction? ParseFaction(string? text, string where)
    {
        if (text is null)
        {
            return null;
        }

        if (!Enum.TryParse(text, ignoreCase: false, out Faction faction))
        {
            throw new CardParseException($"{where} has an unknown faction '{text}'.");
        }

        return faction;
    }

    private static string ParseAbility(string? text)
    {
        if (text is null || text == NoAbility)
        {
            return string.Empty;
        }

        return text;
    }
}
