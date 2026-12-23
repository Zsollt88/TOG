using System.Reflection;
using System.Text.Json;
using TownsOfGyul.CardData.Json;
using TownsOfGyul.CardData.Rules;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Catalog;

// Loads and merges the two seed files; fails fast with every problem at once.
public static class CardCatalogLoader
{
    public const string TextResource = "TownsOfGyul.CardData.Seed.cards.text.json";
    public const string RulesResource = "TownsOfGyul.CardData.Seed.cards.effects.json";

    // The seed shipped inside this assembly.
    public static SeedCardCatalog LoadEmbedded()
    {
        string text = ReadResource(TextResource);
        string rules = ReadResource(RulesResource);
        return Load(text, rules);
    }

    public static SeedCardCatalog Load(string textJson, string rulesJson)
    {
        IReadOnlyList<CardText> texts = Deserialize<List<CardText>>(textJson, "cards.text.json");
        IReadOnlyDictionary<string, CardRules> rules = Deserialize<Dictionary<string, CardRules>>(rulesJson, "cards.effects.json");

        SeedValidator validator = new SeedValidator();
        IReadOnlyList<CardDefinition> definitions = validator.BuildDefinitions(texts, rules);
        if (validator.Errors.Count > 0)
        {
            throw new CardCatalogException(validator.Errors);
        }

        IEnumerable<string> pending = rules.Where(pair => pair.Value.Pending).Select(pair => pair.Key);
        return new SeedCardCatalog(definitions, pending);
    }

    public static string ReadResource(string name)
    {
        Assembly assembly = typeof(CardCatalogLoader).Assembly;
        using Stream? stream = assembly.GetManifestResourceStream(name);
        if (stream is null)
        {
            throw new InvalidOperationException($"The seed resource '{name}' is not embedded.");
        }

        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static T Deserialize<T>(string json, string fileName)
        where T : class
    {
        try
        {
            T? value = JsonSerializer.Deserialize<T>(json, SeedJson.Options);
            if (value is null)
            {
                throw new CardCatalogException(new[] { $"{fileName} is empty." });
            }

            return value;
        }
        catch (JsonException exception)
        {
            throw new CardCatalogException(new[] { $"{fileName} can't be read: {exception.Message}" });
        }
    }
}
