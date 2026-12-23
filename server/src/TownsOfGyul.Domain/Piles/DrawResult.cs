using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Piles;

// The deck after a draw, and the drawn card; Card is null when the deck was empty.
public sealed record DrawResult(Deck Deck, CardInstance? Card)
{
    public bool DrewCard
    {
        get
        {
            return Card is not null;
        }
    }
}
