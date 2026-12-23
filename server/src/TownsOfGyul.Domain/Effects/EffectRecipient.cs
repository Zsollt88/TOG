namespace TownsOfGyul.Domain.Effects;

// Which player an effect's gain goes to, seen from the card's controller.
public enum EffectRecipient
{
    Self,
    Opponent
}
