using System.Text.RegularExpressions;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Markdown;

// Reads "Produce:" lines ("2 common resources + 1 gold/ 1 rare resource + 1 gold") and cost numbers.
public static partial class ResourceTextParser
{
    private const string Nothing = "-";
    private const string VariableX = "X";

    // Null when the card produces nothing or its ability sets the amount ("X common resource").
    public static IReadOnlyList<ResourceText>? ParseProduction(string? text, string cardName)
    {
        if (text is null || text == Nothing)
        {
            return null;
        }

        List<ResourceText> options = new List<ResourceText>();
        foreach (string option in text.Split('/'))
        {
            ResourceText? parsed = ParseOption(option, cardName);
            if (parsed is null)
            {
                return null;
            }

            options.Add(parsed);
        }

        return options;
    }

    // A cost field holds a whole number or X.
    public static bool TryParseCostValue(string text, out int amount, out bool isVariable)
    {
        ArgumentNullException.ThrowIfNull(text);
        isVariable = text == VariableX;
        amount = 0;
        if (isVariable)
        {
            return true;
        }

        return int.TryParse(text, out amount) && amount >= 0;
    }

    // Null when a term is X: the whole option is then decided by the ability.
    private static ResourceText? ParseOption(string option, string cardName)
    {
        int gold = 0;
        int common = 0;
        int rare = 0;
        foreach (string rawTerm in option.Split('+'))
        {
            string term = rawTerm.Trim();
            Match match = TermPattern().Match(term);
            if (!match.Success)
            {
                throw new CardParseException($"'{cardName}' has a production term that can't be read: '{term}'.");
            }

            string number = match.Groups["number"].Value;
            if (number.Equals(VariableX, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            int amount = int.Parse(number);
            ResourceKind kind = ParseKind(match.Groups["kind"].Value);
            switch (kind)
            {
                case ResourceKind.Gold:
                    gold += amount;
                    break;
                case ResourceKind.Common:
                    common += amount;
                    break;
                case ResourceKind.Rare:
                    rare += amount;
                    break;
            }
        }

        return new ResourceText(gold, common, rare);
    }

    private static ResourceKind ParseKind(string word)
    {
        switch (word.ToLowerInvariant())
        {
            case "gold":
                return ResourceKind.Gold;
            case "common":
                return ResourceKind.Common;
            default:
                return ResourceKind.Rare;
        }
    }

    [GeneratedRegex(@"^(?<number>\d+|[Xx])\s+(?<kind>gold|common|rare)(\s+resources?)?$", RegexOptions.IgnoreCase)]
    private static partial Regex TermPattern();
}
