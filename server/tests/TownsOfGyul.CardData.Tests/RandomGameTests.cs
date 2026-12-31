using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Presets;
using TownsOfGyul.CardData.Tests.Support;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.CardData.Tests;

// Whole games over the real cards: everything the options offer, with any X and picks, is accepted.
public sealed class RandomGameTests
{
    [Theory]
    [InlineData("8th", "8th")]
    [InlineData("8th", "Ice Tusk")]
    [InlineData("Ice Tusk", "Ice Tusk")]
    public void Random_games_end_without_a_refused_offer(string townOne, string townTwo)
    {
        SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();
        GameEngine engine = GameEngineFactory.CreateStandard(catalog);
        GameFactory factory = new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator());

        for (int seed = 0; seed < 10; seed++)
        {
            GameState start = factory.Create(StarterPresets.ForTown(catalog, townOne), StarterPresets.ForTown(catalog, townTwo), PlayerId.One, seed);
            RandomBot bot = new RandomBot(engine, GameEngineFactory.CreateOptionsQuery(catalog, engine), seed);

            GameState end = bot.PlayToTheEnd(start);

            Assert.NotNull(end.Outcome);
        }
    }
}
