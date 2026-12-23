using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Api.Games;
using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Controllers;

// Thin HTTP edge over GameService: maps each result case to a status code.
[ApiController]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
    private readonly GameService _games;

    public GamesController(GameService games)
    {
        _games = games;
    }

    [HttpPost]
    [ProducesResponseType<GameCreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult Create(CreateGameRequest request)
    {
        GameOperationResult result = _games.Create(request);
        if (result is GameOperationResult.Created created)
        {
            GameCreatedResponse body = new GameCreatedResponse(created.GameId);
            return CreatedAtAction(nameof(Get), new { id = created.GameId }, body);
        }

        return ToProblem(result);
    }

    // seat picks whose hidden information is shown; leave it out for a spectator view.
    [HttpGet("{id:guid}")]
    [ProducesResponseType<GameView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Get(Guid id, [FromQuery] PlayerId? seat = null)
    {
        GameOperationResult result = _games.View(id, seat);
        return ToResponse(result);
    }

    // Answers with the acting player's view, or 422 with the engine's reason.
    [HttpPost("{id:guid}/actions")]
    [ProducesResponseType<GameView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult Act(Guid id, ActionRequest request)
    {
        GameOperationResult result = _games.Act(id, request);
        return ToResponse(result);
    }

    // Every option for the seat, each dry-run by the engine: available, or the reason it is not.
    [HttpGet("{id:guid}/options")]
    [ProducesResponseType<ActionOptionsView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Options(Guid id, [FromQuery, BindRequired] PlayerId seat)
    {
        GameOperationResult result = _games.Options(id, seat);
        if (result is GameOperationResult.OptionsListed listed)
        {
            return Ok(listed.Options);
        }

        return ToProblem(result);
    }

    private IActionResult ToResponse(GameOperationResult result)
    {
        if (result is GameOperationResult.Accepted accepted)
        {
            return Ok(accepted.View);
        }

        return ToProblem(result);
    }

    private IActionResult ToProblem(GameOperationResult result)
    {
        switch (result)
        {
            case GameOperationResult.Invalid invalid:
                ValidationProblemDetails validation = new ValidationProblemDetails(new Dictionary<string, string[]>
                {
                    ["setup"] = invalid.Errors.ToArray()
                });
                return BadRequest(validation);
            case GameOperationResult.NotFound missing:
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "Game not found", detail: $"No game with id '{missing.GameId}'.");
            case GameOperationResult.Rejected rejected:
                return Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Action rejected", detail: rejected.Reason);
            default:
                throw new InvalidOperationException($"Unexpected result '{result.GetType().Name}'.");
        }
    }
}
