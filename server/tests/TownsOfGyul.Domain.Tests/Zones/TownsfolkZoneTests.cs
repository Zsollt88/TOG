using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Zones;

public sealed class TownsfolkZoneTests
{
    [Fact]
    public void PersonThatFits_IsAdded()
    {
        TownsfolkZone zone = TownsfolkZone.Empty.Add(TestCards.Person(2), totalCapacity: 5);

        TownsfolkZone added = zone.Add(TestCards.Person(3), totalCapacity: 5);

        Assert.Equal(5, added.UsedCapacity);
    }

    [Fact]
    public void PersonThatExceedsCapacity_IsRejected()
    {
        TownsfolkZone zone = TownsfolkZone.Empty.Add(TestCards.Person(3), totalCapacity: 5);

        Assert.False(zone.CanAdd(3, totalCapacity: 5));
        Assert.Throws<InvalidOperationException>(() => zone.Add(TestCards.Person(3), totalCapacity: 5));
    }

    [Fact]
    public void ZeroCostEntry_FitsEvenWithNoCapacity()
    {
        TownsfolkZone zone = TownsfolkZone.Empty.Add(TestCards.Person(0, "ongoing-event"), totalCapacity: 0);

        Assert.Single(zone.Entries);
    }

    [Fact]
    public void Remove_FreesCapacity()
    {
        TownsfolkEntry miner = TestCards.Person(2);
        TownsfolkZone zone = TownsfolkZone.Empty.Add(miner, totalCapacity: 2);

        TownsfolkZone removed = zone.Remove(miner.Card.InstanceId);

        Assert.Equal(0, removed.UsedCapacity);
    }

    [Fact]
    public void CountOf_CountsCopiesOfOneDefinition()
    {
        TownsfolkZone zone = TownsfolkZone.Empty
            .Add(TestCards.Person(1, "hunter"), totalCapacity: 9)
            .Add(TestCards.Person(1, "hunter"), totalCapacity: 9)
            .Add(TestCards.Person(1, "miner"), totalCapacity: 9);

        Assert.Equal(2, zone.CountOf("hunter"));
    }
}
