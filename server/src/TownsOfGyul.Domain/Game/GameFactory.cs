using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Randomness;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game;

// Validates both players' choices and builds the opening state, ready for mulligans.
public sealed class GameFactory
{
    private readonly ICardInstanceFactory _instances;
    private readonly StarterBuildingZoneValidator _zoneValidator;
    private readonly DeckValidator _deckValidator;
    private readonly ResourceAmount _startingResources;

    // startingResources defaults to the house rule (SetupRules.StartingResources: 5 gold).
    public GameFactory(ICardInstanceFactory instances, StarterBuildingZoneValidator zoneValidator, DeckValidator deckValidator, ResourceAmount? startingResources = null)
    {
        ArgumentNullException.ThrowIfNull(instances);
        ArgumentNullException.ThrowIfNull(zoneValidator);
        ArgumentNullException.ThrowIfNull(deckValidator);
        _instances = instances;
        _zoneValidator = zoneValidator;
        _deckValidator = deckValidator;
        _startingResources = startingResources ?? SetupRules.StartingResources;
    }

    // Every problem with both setups, so the caller can show them together.
    public ValidationResult Validate(PlayerSetup one, PlayerSetup two)
    {
        List<string> errors = new List<string>();
        AddErrors(errors, "Player one", one);
        AddErrors(errors, "Player two", two);
        return new ValidationResult(errors);
    }

    public GameState Create(PlayerSetup one, PlayerSetup two, PlayerId startingPlayer, int seed)
    {
        ValidationResult validation = Validate(one, two);
        if (!validation.IsValid)
        {
            throw new ArgumentException(string.Join(" ", validation.Errors));
        }

        IRandomSource random = new SeededRandomSource(seed);
        Player playerOne = CreatePlayer(PlayerId.One, one, random);
        Player playerTwo = CreatePlayer(PlayerId.Two, two, random);

        return new GameState(
            seed,
            Round: 0,
            TurnPhase.Setup,
            startingPlayer,
            startingPlayer,
            playerOne,
            playerTwo,
            ImmutableList<GameAction>.Empty,
            ImmutableList<ActiveEffect>.Empty,
            Outcome: null);
    }

    private void AddErrors(List<string> errors, string label, PlayerSetup setup)
    {
        ArgumentNullException.ThrowIfNull(setup);
        ValidationResult zone = _zoneValidator.Validate(setup.TownId, setup.StarterBuildings);
        ValidationResult deck = _deckValidator.Validate(setup.TownId, setup.Deck);
        foreach (string error in zone.Errors.Concat(deck.Errors))
        {
            errors.Add($"{label}: {error}");
        }
    }

    private Player CreatePlayer(PlayerId id, PlayerSetup setup, IRandomSource random)
    {
        BuildingZone buildings = BuildingZone.Empty;
        foreach (StarterBuilding starter in setup.StarterBuildings)
        {
            CardInstance card = _instances.Create(starter.Definition.Id, Zone.Building) with { IsFaceUp = starter.FaceUp };
            buildings = buildings.Add(new PlacedBuilding(card, starter.Definition.Level));
        }

        IEnumerable<CardInstance> deckCards = setup.Deck.Select(definition => _instances.Create(definition.Id, Zone.Deck));
        Deck shuffled = Deck.From(deckCards).Shuffle(random);
        OpeningHand opening = OpeningHand.Deal(shuffled);

        return new Player(
            id,
            setup.TownId,
            _startingResources,
            VictoryPoints: 0,
            opening.Deck,
            opening.Hand,
            DiscardPile.Empty,
            buildings,
            TownsfolkZone.Empty,
            HasPassed: false,
            MulliganUsed: false,
            IsReady: false);
    }
}
