using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Text;

// A printed play cost; Variable names the resource paid as X, if any.
public sealed record CostText(int Gold = 0, int Common = 0, int Rare = 0, ResourceKind? Variable = null);
