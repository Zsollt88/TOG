using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Options;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.Api.Games;

// Use cases behind the games endpoints: create, view, act. Rules stay in the Domain engine.
public sealed class GameService
{
    private readonly IGameStore _store;
    private readonly GameFactory _factory;
    private readonly GameEngine _engine;
    private readonly SetupRequestMapper _setups;
    private readonly ISeedSource _seeds;
    private readonly ActionOptionsQuery _options;

    public GameService(IGameStore store, GameFactory factory, GameEngine engine, SetupRequestMapper setups, ISeedSource seeds, ActionOptionsQuery options)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(setups);
        ArgumentNullException.ThrowIfNull(seeds);
        ArgumentNullException.ThrowIfNull(options);
        _store = store;
        _factory = factory;
        _engine = engine;
        _setups = setups;
        _seeds = seeds;
        _options = options;
    }

    public GameOperationResult Create(CreateGameRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        List<string> errors = new List<string>();
        PlayerSetup? one = _setups.ToSetup(request.PlayerOne, "Player one", errors);
        PlayerSetup? two = _setups.ToSetup(request.PlayerTwo, "Player two", errors);
        if (one is null || two is null)
        {
            return new GameOperationResult.Invalid(errors);
        }

        ValidationResult validation = _factory.Validate(one, two);
        if (!validation.IsValid)
        {
            return new GameOperationResult.Invalid(validation.Errors.ToArray());
        }

        int seed = request.Seed ?? _seeds.NextSeed();
        GameState state = _factory.Create(one, two, request.StartingPlayer, seed);
        GameSession session = _store.Add(state);
        return new GameOperationResult.Created(session.Id);
    }

    public GameOperationResult View(Guid gameId, PlayerId? viewer)
    {
        if (!_store.TryGet(gameId, out GameSession session))
        {
            return new GameOperationResult.NotFound(gameId);
        }

        GameView view = GameViewFactory.Create(gameId, session.State, viewer);
        return new GameOperationResult.Accepted(view);
    }

    // Only that seat's own options: they name its hand cards, which the opponent must not learn.
    public GameOperationResult Options(Guid gameId, PlayerId seat)
    {
        if (!_store.TryGet(gameId, out GameSession session))
        {
            return new GameOperationResult.NotFound(gameId);
        }

        IReadOnlyList<ActionOption> options = _options.For(session.State, seat);
        return new GameOperationResult.OptionsListed(ActionOptionsViewFactory.Create(gameId, seat, options));
    }

    // The answer is the acting player's own view, so the client never sees the other hand.
    public GameOperationResult Act(Guid gameId, ActionRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!_store.TryGet(gameId, out GameSession session))
        {
            return new GameOperationResult.NotFound(gameId);
        }

        ActionResult result;
        try
        {
            GameAction action = ActionRequestMapper.ToAction(request);
            result = session.Apply(state => _engine.Apply(state, action));
        }
        catch (ArgumentException exception)
        {
            // A payload the Domain refuses to even build, e.g. a negative X.
            return new GameOperationResult.Rejected(exception.Message);
        }

        if (!result.Accepted)
        {
            return new GameOperationResult.Rejected(result.RejectionReason ?? "The action was rejected.");
        }

        GameView view = GameViewFactory.Create(gameId, result.State, request.Player);
        return new GameOperationResult.Accepted(view);
    }
}
