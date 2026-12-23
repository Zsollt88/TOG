using TownsOfGyul.CardData.Markdown;
using TownsOfGyul.CardData.Text;

// Regenerates cards.text.json from Cards/*/*.md (PLAN.md 3.5 step 2).
// Usage: dotnet run --project server/tools/TownsOfGyul.CardConverter [--check]
// --check writes nothing and exits 1 when the committed JSON is stale.
bool checkOnly = args.Contains("--check");
string repoRoot = RepoRoot.Find(Directory.GetCurrentDirectory());
string cardsDirectory = Path.Combine(repoRoot, "Cards");
string output = Path.Combine(repoRoot, "server", "src", "TownsOfGyul.CardData", "Seed", "cards.text.json");

IReadOnlyList<CardText> cards = CardFolderReader.ReadAll(cardsDirectory);
string json = CardTextSerializer.Serialize(cards);

if (checkOnly)
{
    string current = string.Empty;
    if (File.Exists(output))
    {
        current = File.ReadAllText(output).Replace("\r\n", "\n");
    }

    if (current != json)
    {
        Console.Error.WriteLine("cards.text.json is stale. Run the converter without --check.");
        return 1;
    }

    Console.WriteLine($"cards.text.json is up to date ({cards.Count} cards).");
    return 0;
}

File.WriteAllText(output, json);
Console.WriteLine($"Wrote {cards.Count} cards to {output}.");
return 0;

// The repo root is the first folder upwards holding both Cards/ and server/.
internal static class RepoRoot
{
    public static string Find(string start)
    {
        DirectoryInfo? current = new DirectoryInfo(start);
        while (current is not null)
        {
            bool hasCards = Directory.Exists(Path.Combine(current.FullName, "Cards"));
            bool hasServer = Directory.Exists(Path.Combine(current.FullName, "server"));
            if (hasCards && hasServer)
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Run this inside the repository: no folder above holds Cards/ and server/.");
    }
}
