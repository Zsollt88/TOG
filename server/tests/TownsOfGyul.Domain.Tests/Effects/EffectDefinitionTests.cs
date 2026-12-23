using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Tests.Effects;

public sealed class EffectDefinitionTests
{
    [Fact]
    public void ActivationCost_OnlyOnActivatedAbilities()
    {
        CardCost cost = new CardCost(new ResourceAmount(Gold: 1));

        Assert.Throws<ArgumentException>(() => new EffectDefinition(EffectTrigger.OnPlay, EffectDuration.Instant, new GainVictoryPoints(1), cost));
    }

    [Fact]
    public void NegativeVictoryPoints_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GainVictoryPoints(-1));
    }

    [Fact]
    public void BlankCustomEffectId_Throws()
    {
        Assert.Throws<ArgumentException>(() => new CustomEffect(""));
    }
}
