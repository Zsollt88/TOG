using System.Text.RegularExpressions;

namespace TownsOfGyul.CardData.Markdown;

// Splits a card file into header blocks and field lines; knows the format, not the fields' meaning.
public static partial class RawCardReader
{
    public static IReadOnlyList<RawCard> Read(string markdown, string sourceName)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        List<RawCard> cards = new List<RawCard>();
        string? name = null;
        Dictionary<string, string> fields = new Dictionary<string, string>(StringComparer.Ordinal);

        string[] lines = markdown.Replace("\r\n", "\n").Split('\n');
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            Match header = HeaderPattern().Match(line);
            if (header.Success)
            {
                AddCard(cards, name, fields);
                name = header.Groups["name"].Value.Trim();
                fields = new Dictionary<string, string>(StringComparer.Ordinal);
                continue;
            }

            if (name is null)
            {
                throw new CardParseException($"{sourceName}: text before the first card header: '{line}'.");
            }

            AddField(fields, line, name, sourceName);
        }

        AddCard(cards, name, fields);
        return cards;
    }

    private static void AddCard(List<RawCard> cards, string? name, Dictionary<string, string> fields)
    {
        if (name is not null)
        {
            cards.Add(new RawCard(name, fields));
        }
    }

    private static void AddField(Dictionary<string, string> fields, string line, string cardName, string sourceName)
    {
        int colon = line.IndexOf(':');
        if (colon <= 0)
        {
            throw new CardParseException($"{sourceName}: '{cardName}' has a line without 'Field:': '{line}'.");
        }

        string field = line.Substring(0, colon).Trim();
        string value = StripTerminator(line.Substring(colon + 1));
        if (!CardFields.IsKnown(field))
        {
            throw new CardParseException($"{sourceName}: '{cardName}' has an unknown field '{field}'.");
        }

        if (!fields.TryAdd(field, value))
        {
            throw new CardParseException($"{sourceName}: '{cardName}' repeats the field '{field}'.");
        }
    }

    // Every field line ends with one comma; commas inside the value are kept.
    private static string StripTerminator(string value)
    {
        string trimmed = value.Trim();
        if (trimmed.EndsWith(','))
        {
            trimmed = trimmed.Substring(0, trimmed.Length - 1).TrimEnd();
        }

        return trimmed;
    }

    [GeneratedRegex("^##(?<name>.+?)##$")]
    private static partial Regex HeaderPattern();
}
