using System.Text.Json;
using TownsOfGyul.CardData.Json;

namespace TownsOfGyul.CardData.Text;

// Writes cards.text.json exactly as the converter commits it, so a test can detect a stale file.
public static class CardTextSerializer
{
    public static string Serialize(IReadOnlyList<CardText> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        string json = JsonSerializer.Serialize(cards, SeedJson.Options);
        return json + "\n";
    }
}
