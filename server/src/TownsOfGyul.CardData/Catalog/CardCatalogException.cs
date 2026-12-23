namespace TownsOfGyul.CardData.Catalog;

// The seed data is inconsistent; carries every problem found, not just the first.
public sealed class CardCatalogException : Exception
{
    public CardCatalogException(IReadOnlyList<string> errors)
        : base("The card catalog is invalid:" + Environment.NewLine + string.Join(Environment.NewLine, errors))
    {
        Errors = errors;
    }

    public IReadOnlyList<string> Errors { get; }
}
