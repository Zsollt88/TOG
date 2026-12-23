using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Markdown;

// Reads every Cards/<Town>/<Town>_<Category>.md file; the folder name is the TownId (D5).
public static class CardFolderReader
{
    public const string NeutralFolder = "Neutral";

    private static readonly (string Suffix, CardCategory Category)[] FileKinds = new[]
    {
        ("_Buildings.md", CardCategory.Building),
        ("_Townsfolks.md", CardCategory.Person),
        ("_Events.md", CardCategory.Event)
    };

    public static IReadOnlyList<CardText> ReadAll(string cardsDirectory)
    {
        if (!Directory.Exists(cardsDirectory))
        {
            throw new DirectoryNotFoundException($"No Cards folder at '{cardsDirectory}'.");
        }

        List<CardText> cards = new List<CardText>();
        IEnumerable<string> towns = Directory.GetDirectories(cardsDirectory).OrderBy(path => path, StringComparer.Ordinal);
        foreach (string townDirectory in towns)
        {
            cards.AddRange(ReadTown(townDirectory));
        }

        return cards;
    }

    private static IEnumerable<CardText> ReadTown(string townDirectory)
    {
        string folder = Path.GetFileName(townDirectory);
        string? townId = folder;
        if (folder == NeutralFolder)
        {
            townId = null;
        }

        List<CardText> cards = new List<CardText>();
        IEnumerable<string> files = Directory.GetFiles(townDirectory, "*.md").OrderBy(path => path, StringComparer.Ordinal);
        foreach (string file in files)
        {
            string sourceName = $"{folder}/{Path.GetFileName(file)}";
            CardCategory category = CategoryOf(file, sourceName);
            string markdown = File.ReadAllText(file);
            cards.AddRange(MarkdownCardParser.Parse(markdown, townId, category, sourceName));
        }

        return cards;
    }

    private static CardCategory CategoryOf(string file, string sourceName)
    {
        foreach ((string suffix, CardCategory category) in FileKinds)
        {
            if (file.EndsWith(suffix, StringComparison.Ordinal))
            {
                return category;
            }
        }

        throw new CardParseException($"{sourceName}: the file name must end with _Buildings, _Townsfolks or _Events.");
    }
}
