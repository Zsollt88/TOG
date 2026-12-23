using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Tests.Effects;

public sealed class TargetSpecTests
{
    [Fact]
    public void AutomaticSpec_MustTakeEveryMatch()
    {
        Assert.Throws<ArgumentException>(() => new TargetSpec(EffectRecipient.Self, TargetFilter.AnyCard, TargetSelection.Automatic, TargetCount.Exactly(1)));
    }

    [Fact]
    public void PlayerChosenSpec_CanNotTakeAll()
    {
        Assert.Throws<ArgumentException>(() => new TargetSpec(EffectRecipient.Self, TargetFilter.AnyCard, TargetSelection.PlayerChosen, TargetCount.All));
    }

    [Fact]
    public void EqualsX_RequiresXPicks()
    {
        Assert.Equal(3, TargetCount.EqualsX.RequiredPicks(3));
        Assert.Equal(2, TargetCount.Exactly(2).RequiredPicks(5));
    }

    [Fact]
    public void ModifyCost_ReducesByFlatPlusX()
    {
        Assert.Equal(7, new ModifyCost(ReductionPerX: 2, FlatReduction: 1).ReductionFor(3));
    }
}
