using TownsOfGyul.Api.Games;
using TownsOfGyul.Api.Json;
using TownsOfGyul.Api.OpenApi;
using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Setup;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Controllers serialize with the MVC options; the OpenAPI document reads the minimal-API ones.
builder.Services.AddControllers().AddJsonOptions(options => ApiJsonOptions.Configure(options.JsonSerializerOptions));
builder.Services.ConfigureHttpJsonOptions(options => ApiJsonOptions.Configure(options.SerializerOptions));
builder.Services.AddProblemDetails();
builder.Services.AddGameOpenApi();

// Injected instead of DateTime.UtcNow so tests can fake the clock.
builder.Services.AddSingleton(TimeProvider.System);

// Loaded before the app starts: a broken seed stops the server with every error listed.
SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();
builder.Services.AddSingleton(catalog);
builder.Services.AddSingleton<ICardCatalog>(catalog);
GameEngine engine = GameEngineFactory.CreateStandard(catalog);
builder.Services.AddSingleton(engine);
builder.Services.AddSingleton(GameEngineFactory.CreateOptionsQuery(catalog, engine));
builder.Services.AddSingleton(new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator()));
builder.Services.AddSingleton<IGameStore, InMemoryGameStore>();
builder.Services.AddSingleton<ISeedSource, RandomSeedSource>();
builder.Services.AddSingleton<SetupRequestMapper>();
builder.Services.AddSingleton<GameService>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapGameOpenApi();
}

app.MapControllers();

app.Run();

// Exposes Program to WebApplicationFactory in the integration tests.
public partial class Program
{
}
