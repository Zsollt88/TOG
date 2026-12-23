namespace TownsOfGyul.CardData.Markdown;

// The Markdown has a defect the converter refuses to guess around.
public sealed class CardParseException : Exception
{
    public CardParseException(string message)
        : base(message)
    {
    }
}
