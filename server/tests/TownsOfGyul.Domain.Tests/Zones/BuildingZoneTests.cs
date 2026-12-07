using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Zones;

public sealed class BuildingZoneTests
{
    [Theory]
    [InlineData(BuildingLevel.I, 9)]
    [InlineData(BuildingLevel.II, 3)]
    [InlineData(BuildingLevel.III, 1)]
    public void AddingPastTheLevelLimit_IsRejected(BuildingLevel level, int limit)
    {
        BuildingZone zone = BuildingZone.Empty;
        for (int index = 0; index < limit; index++)
        {
            zone = zone.Add(TestCards.Building(level, faceUp: false));
        }

        Assert.False(zone.CanAdd(level));
        Assert.Throws<InvalidOperationException>(() => zone.Add(TestCards.Building(level, faceUp: false)));
    }

    [Fact]
    public void FaceDownBuildings_CountTowardTheLimit()
    {
        BuildingZone zone = TestCards.ZoneWith(TestCards.Building(BuildingLevel.III, faceUp: false));

        Assert.Equal(1, zone.CountAtLevel(BuildingLevel.III));
        Assert.Equal(0, zone.CountFaceUpAtLevel(BuildingLevel.III));
        Assert.False(zone.CanAdd(BuildingLevel.III));
    }

    [Fact]
    public void Add_LeavesTheOriginalZoneUnchanged()
    {
        BuildingZone original = BuildingZone.Empty;

        BuildingZone changed = original.Add(TestCards.Building(BuildingLevel.I, faceUp: true));

        Assert.Empty(original.Buildings);
        Assert.Single(changed.Buildings);
    }

    [Fact]
    public void Replace_SameLevel_SwapsTheBuilding()
    {
        PlacedBuilding old = TestCards.Building(BuildingLevel.II, faceUp: true);
        PlacedBuilding replacement = TestCards.Building(BuildingLevel.II, faceUp: false, "alloy");
        BuildingZone zone = TestCards.ZoneWith(old);

        BuildingZone replaced = zone.Replace(old.Card.InstanceId, replacement);

        Assert.False(replaced.Contains(old.Card.InstanceId));
        Assert.True(replaced.Contains(replacement.Card.InstanceId));
        Assert.Equal(1, replaced.CountAtLevel(BuildingLevel.II));
    }

    [Fact]
    public void Replace_DifferentLevel_IsRejected()
    {
        PlacedBuilding old = TestCards.Building(BuildingLevel.I, faceUp: true);
        BuildingZone zone = TestCards.ZoneWith(old);

        Assert.Throws<InvalidOperationException>(() => zone.Replace(old.Card.InstanceId, TestCards.Building(BuildingLevel.II, faceUp: false)));
    }

    [Fact]
    public void WithCard_StoresTheRevealedCopy()
    {
        PlacedBuilding hidden = TestCards.Building(BuildingLevel.I, faceUp: false);
        BuildingZone zone = TestCards.ZoneWith(hidden);

        CardInstance revealed = hidden.Card with { IsFaceUp = true };
        BuildingZone changed = zone.WithCard(revealed);

        Assert.True(changed.Get(hidden.Card.InstanceId).Card.IsFaceUp);
        Assert.Equal(1, changed.CountFaceUpAtLevel(BuildingLevel.I));
    }

    [Fact]
    public void AddingTheSameCopyTwice_IsRejected()
    {
        PlacedBuilding building = TestCards.Building(BuildingLevel.I, faceUp: true);
        BuildingZone zone = TestCards.ZoneWith(building);

        Assert.Throws<InvalidOperationException>(() => zone.Add(building));
    }

    [Fact]
    public void PlacedBuilding_OutsideTheBuildingZone_Throws()
    {
        CardInstance inHand = new CardInstanceFactory().Create("furnace", Zone.Hand);

        Assert.Throws<ArgumentException>(() => new PlacedBuilding(inHand, BuildingLevel.I));
    }
}
