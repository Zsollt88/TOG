namespace TownsOfGyul.CardData.Text;

// A concrete gold/common/rare amount as written in the seed JSON.
public sealed record ResourceText(int Gold = 0, int Common = 0, int Rare = 0);
