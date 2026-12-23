using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Setup;

public sealed class TownLegalitySpecificationTests
{
    private readonly TownLegalitySpecification _eighth = new TownLegalitySpecification("8th");

    [Fact]
    public void OwnTownCard_IsLegal()
    {
        Assert.True(_eighth.IsSatisfiedBy(TestDefinitions.Building("furnace", BuildingLevel.I, "8th")));
    }

    [Fact]
    public void OffTownCard_IsRejected()
    {
        Assert.False(_eighth.IsSatisfiedBy(TestDefinitions.Building("igloo", BuildingLevel.I, "Ice Tusk")));
    }

    [Fact]
    public void NeutralCard_IsLegalEverywhere()
    {
        Assert.True(_eighth.IsSatisfiedBy(TestDefinitions.Building("well", BuildingLevel.I, townId: null)));
    }

    [Fact]
    public void BlankTown_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TownLegalitySpecification(" "));
    }
}
