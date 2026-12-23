using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Tests.Cards;

public sealed class CardInstanceTests
{
    private readonly CardInstanceFactory _factory = new CardInstanceFactory();

    [Fact]
    public void Factory_GivesEachInstanceAUniqueId()
    {
        CardInstance first = _factory.Create("furnace", Zone.Building);
        CardInstance second = _factory.Create("furnace", Zone.Building);

        Assert.NotEqual(first.InstanceId, second.InstanceId);
    }

    [Fact]
    public void Factory_CreatesFaceDownUnusedInstanceWithoutStatus()
    {
        CardInstance instance = _factory.Create("furnace", Zone.Deck);

        Assert.False(instance.IsFaceUp);
        Assert.False(instance.IsUsed);
        Assert.Equal(StatusFlags.None, instance.Status);
        Assert.Equal(Zone.Deck, instance.Zone);
    }

    [Fact]
    public void TwoInstances_ShareOneDefinition()
    {
        CardInstance first = _factory.Create("furnace", Zone.Building);
        CardInstance second = _factory.Create("furnace", Zone.Building);

        Assert.Equal(first.DefinitionId, second.DefinitionId);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Factory_BlankDefinitionId_Throws()
    {
        Assert.Throws<ArgumentException>(() => _factory.Create(" ", Zone.Deck));
    }

    [Fact]
    public void EmptyInstanceId_Throws()
    {
        Assert.Throws<ArgumentException>(() => new CardInstance(
            Guid.Empty,
            "furnace",
            Zone.Deck,
            IsFaceUp: false,
            IsUsed: false,
            StatusFlags.None));
    }

    [Fact]
    public void FaceUpAndUsed_ChangeIndependently()
    {
        CardInstance instance = _factory.Create("furnace", Zone.Building);

        CardInstance revealed = instance with { IsFaceUp = true };
        CardInstance tapped = revealed with { IsUsed = true };
        CardInstance untapped = tapped with { IsUsed = false };

        Assert.False(revealed.IsUsed);
        Assert.True(tapped.IsFaceUp);
        Assert.True(untapped.IsFaceUp);
        Assert.Equal(instance.InstanceId, untapped.InstanceId);
    }
}
