using Microsoft.AspNetCore.Mvc;
using TownsOfGyul.CardData.Catalog;

namespace TownsOfGyul.Api.Controllers;

// The towns a player can pick (D5: towns are data, so this list grows with Cards/ folders).
[ApiController]
[Route("api/towns")]
public sealed class TownsController : ControllerBase
{
    private readonly SeedCardCatalog _catalog;

    public TownsController(SeedCardCatalog catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<string>> GetAll()
    {
        return Ok(_catalog.Towns);
    }
}
