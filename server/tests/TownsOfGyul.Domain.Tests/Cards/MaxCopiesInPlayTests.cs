using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Tests.Cards;

public sealed class MaxCopiesInPlayTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void BelowLimit_AllowsPlaying(int copiesInPlay)
    {
        MaxCopiesInPlay restriction = new MaxCopiesInPlay(2);

        Assert.True(restriction.AllowsPlaying(copiesInPlay));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void AtOrAboveLimit_BlocksPlaying(int copiesInPlay)
    {
        MaxCopiesInPlay restriction = new MaxCopiesInPlay(2);

        Assert.False(restriction.AllowsPlaying(copiesInPlay));
    }

    [Fact]
    public void NegativeCopies_Throws()
    {
        MaxCopiesInPlay restriction = new MaxCopiesInPlay(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => restriction.AllowsPlaying(-1));
    }

    [Fact]
    public void LimitBelowOne_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MaxCopiesInPlay(0));
    }
}
