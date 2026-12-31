using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Presets;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Options;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.CardData.Tests.Support;

// A round-1 table on the shipped catalog: lay cards out, act as either seat, read the result.
// The building zones start empty and both purses are full unless a test says otherwise.
public sealed class CardTable
{
    private static readonly SeedCardCatalog Catalog = CardCatalogLoader.LoadEmbedded();

    private readonly GameEngine _engine = GameEngineFactory.CreateStandard(Catalog);
    private readonly CardInstanceFactory _instances = new CardInstanceFactory();

    public CardTable()
    {
        GameFactory factory = new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator());
        State = factory.Create(StarterPresets.ForTown(Catalog, "8th"), StarterPresets.ForTown(Catalog, "Ice Tusk"), PlayerId.One, seed: 5);
        Do(new KeepHandAction(PlayerId.One));
        Do(new KeepHandAction(PlayerId.Two));
        foreach (Player player in State.Players.ToArray())
        {
            State = State.WithPlayer(player with { Buildings = BuildingZone.Empty });
        }

        Purse(PlayerId.One, 20, 20, 20);
        Purse(PlayerId.Two, 20, 20, 20);
    }

    public GameState State { get; private set; }

    public Player One
    {
        get
        {
            return State.PlayerOne;
        }
    }

    public Player Two
    {
        get
        {
            return State.PlayerTwo;
        }
    }

    public void Purse(PlayerId seat, int gold, int common, int rare)
    {
        State = State.WithPlayer(State.GetPlayer(seat) with { Resources = new ResourceAmount(gold, common, rare) });
    }

    public Guid Building(string id, PlayerId seat = PlayerId.One, bool faceUp = true)
    {
        BuildingDefinition definition = (BuildingDefinition)Catalog.Get(id);
        CardInstance card = _instances.Create(id, Zone.Building) with { IsFaceUp = faceUp };
        Player player = State.GetPlayer(seat);
        State = State.WithPlayer(player with { Buildings = player.Buildings.Add(new PlacedBuilding(card, definition.Level)) });
        return card.InstanceId;
    }

    // Placed straight on the table, so capacity never gets in a test's way.
    public Guid Person(string id, PlayerId seat = PlayerId.One, bool used = false)
    {
        CardInstance card = _instances.Create(id, Zone.Townsfolk) with { IsFaceUp = true, IsUsed = used };
        Player player = State.GetPlayer(seat);
        TownsfolkZone townsfolk = player.Townsfolk.Add(new TownsfolkEntry(card, 0), int.MaxValue);
        State = State.WithPlayer(player with { Townsfolk = townsfolk });
        return card.InstanceId;
    }

    // One more person than the buildings can house, as after replacing a face-up building.
    public void Overfill(PlayerId seat)
    {
        CardInstance card = _instances.Create("engineer", Zone.Townsfolk) with { IsFaceUp = true };
        Player player = State.GetPlayer(seat);
        int tooMany = new CapacityCalculator().Calculate(player.Buildings) + 1;
        TownsfolkZone townsfolk = player.Townsfolk.Add(new TownsfolkEntry(card, tooMany), int.MaxValue);
        State = State.WithPlayer(player with { Townsfolk = townsfolk });
    }

    public Guid InHand(string id, PlayerId seat = PlayerId.One)
    {
        CardInstance card = _instances.Create(id, Zone.Hand);
        Player player = State.GetPlayer(seat);
        State = State.WithPlayer(player with { Hand = player.Hand.Add(card) });
        return card.InstanceId;
    }

    // What the seat to act gained by a free activation (a ResourceAmount can't hold a loss).
    public ResourceAmount Activate(Guid cardId, int x = 0, params Guid[] targets)
    {
        PlayerId seat = State.ActivePlayer;
        ResourceAmount before = State.GetPlayer(seat).Resources;
        Do(new ActivateCardAction(seat, cardId, 0, x, targets));
        return State.GetPlayer(seat).Resources - before;
    }

    public Guid Play(string id, int x = 0, int option = 0, params Guid[] targets)
    {
        PlayerId seat = State.ActivePlayer;
        Guid cardId = InHand(id, seat);
        Do(new PlayCardAction(seat, cardId, x, targets, option));
        return cardId;
    }

    // The opponent sits this one out, so the same seat acts again.
    public void OpponentPasses()
    {
        Do(new PassAction(State.ActivePlayer));
    }

    // Everyone passes: Scoring and the next Upkeep run.
    public void EndRound()
    {
        int round = State.Round;
        while (State.Round == round && !State.IsOver)
        {
            Do(new PassAction(State.ActivePlayer));
        }
    }

    public void Do(GameAction action)
    {
        ActionResult result = _engine.Apply(State, action);
        Assert.True(result.Accepted, result.RejectionReason);
        State = result.State;
    }

    public string? Refusal(GameAction action)
    {
        return _engine.Apply(State, action).RejectionReason;
    }

    public ActionOption Option(Guid cardId)
    {
        return GameEngineFactory.CreateOptionsQuery(Catalog, _engine)
            .For(State, State.ActivePlayer)
            .First(option => option.CardId == cardId);
    }
}
