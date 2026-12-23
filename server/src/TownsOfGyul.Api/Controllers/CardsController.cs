using Microsoft.AspNetCore.Mvc;
using TownsOfGyul.Api.Cards;
using TownsOfGyul.Api.Contracts.Cards;
using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Api.Controllers;

// The card catalog: public, static reference data the client renders cards from.
[ApiController]
[Route("api/cards")]
public sealed class CardsController : ControllerBase
{
    private readonly SeedCardCatalog _catalog;

    public CardsController(SeedCardCatalog catalog)
    {
        _catalog = catalog;
    }

    // Every card, or only the cards legal for one town (its own plus neutral ones).
    [HttpGet]
    public ActionResult<IReadOnlyList<CardDefinitionView>> GetAll([FromQuery] string? town = null)
    {
        IEnumerable<CardDefinition> cards = _catalog.All;
        if (town is not null)
        {
            cards = cards.Where(card => card.TownId == town || card.IsNeutral);
        }

        CardDefinitionView[] views = cards.Select(card => CardViewFactory.Create(card, _catalog)).ToArray();
        return Ok(views);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<CardDefinitionView> Get(string id)
    {
        if (!_catalog.TryGet(id, out CardDefinition definition))
        {
            return NotFound();
        }

        return Ok(CardViewFactory.Create(definition, _catalog));
    }
}
