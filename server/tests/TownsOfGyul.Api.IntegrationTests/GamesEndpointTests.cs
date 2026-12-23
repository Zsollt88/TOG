using System.Net;
using System.Net.Http.Json;
using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Api.IntegrationTests.Support;
using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.IntegrationTests;

// Wiring and serialization of /api/games; the rules themselves are covered by the Domain tests.
public sealed class GamesEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public GamesEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Creating_a_preset_game_returns_201_with_its_location()
    {
        CreateGameRequest request = new CreateGameRequest(new PlayerSetupRequest("8th"), new PlayerSetupRequest("8th"));

        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/games", request, ApiJson.Options);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        GameCreatedResponse? created = await response.Content.ReadFromJsonAsync<GameCreatedResponse>(ApiJson.Options);
        Assert.EndsWith($"/api/games/{created!.GameId}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task An_invalid_setup_returns_400_listing_every_problem()
    {
        string body = """{ "playerOne": { "townId": "Atlantis" }, "playerTwo": { "townId": "8th", "deck": ["furnace"] } }""";
        StringContent content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _client.PostAsync("/api/games", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string problem = await response.Content.ReadAsStringAsync();
        Assert.Contains("Atlantis", problem);
        Assert.Contains("starterBuildings and deck", problem);
    }

    [Fact]
    public async Task A_hand_built_setup_breaking_domain_rules_is_rejected()
    {
        string body = """
            { "playerOne": { "townId": "8th", "starterBuildings": [{ "cardId": "furnace", "faceUp": true }], "deck": ["furnace"] },
              "playerTwo": { "townId": "8th" } }
            """;
        StringContent content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _client.PostAsync("/api/games", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("30 cards", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task An_unknown_game_is_404()
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/games/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task A_new_game_starts_in_setup_with_six_cards_dealt()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        GameView view = await ApiJson.GetView(_client, gameId, "One");

        Assert.Equal(TurnPhase.Setup, view.Phase);
        Assert.Equal(0, view.Round);
        Assert.All(view.Players, player => Assert.Equal(6, player.HandCount));
        Assert.All(view.Players, player => Assert.Equal(24, player.DeckCount));
        Assert.Equal(new[] { "8th", "Ice Tusk" }, view.Players.Select(player => player.TownId));
    }

    [Fact]
    public async Task Actions_advance_the_game_and_answer_with_the_actors_view()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        await ApiJson.PostAction(_client, gameId, """{ "type": "KeepHand", "player": "One" }""");
        // The discriminator may come after other properties.
        HttpResponseMessage kept = await ApiJson.PostAction(_client, gameId, """{ "player": "Two", "type": "KeepHand" }""");
        Assert.Equal(HttpStatusCode.OK, kept.StatusCode);

        GameView before = await ApiJson.GetView(_client, gameId, "One");
        BuildingView furnace = before.Players[0].Buildings.First(building => building.IsFaceUp);
        HttpResponseMessage response = await ApiJson.PostAction(_client, gameId, $$"""{ "type": "ActivateCard", "player": "One", "cardId": "{{furnace.InstanceId}}" }""");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        GameView after = (await response.Content.ReadFromJsonAsync<GameView>(ApiJson.Options))!;
        Assert.Equal(PlayerId.One, after.Viewer);
        Assert.Equal(TurnPhase.Activation, after.Phase);
        Assert.Equal(PlayerId.Two, after.ActivePlayer);
        // The 5 starting gold plus the furnace's 1 common.
        Assert.Equal(new ResourceView(5, 1, 0), after.Players[0].Resources);
    }

    [Fact]
    public async Task A_new_game_starts_both_players_with_five_gold()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        GameView view = await ApiJson.GetView(_client, gameId);

        Assert.All(view.Players, player => Assert.Equal(new ResourceView(5, 0, 0), player.Resources));
    }

    [Fact]
    public async Task Both_passing_starts_the_next_round()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        await ApiJson.PostAction(_client, gameId, """{ "type": "KeepHand", "player": "One" }""");
        await ApiJson.PostAction(_client, gameId, """{ "type": "KeepHand", "player": "Two" }""");
        await ApiJson.PostAction(_client, gameId, """{ "type": "Pass", "player": "One" }""");
        await ApiJson.PostAction(_client, gameId, """{ "type": "Pass", "player": "Two" }""");

        GameView view = await ApiJson.GetView(_client, gameId);

        Assert.Equal(2, view.Round);
        Assert.Equal(TurnPhase.Activation, view.Phase);
    }

    [Fact]
    public async Task A_rejected_action_is_422_with_the_engines_reason_and_changes_nothing()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        await ApiJson.PostAction(_client, gameId, """{ "type": "KeepHand", "player": "One" }""");
        await ApiJson.PostAction(_client, gameId, """{ "type": "KeepHand", "player": "Two" }""");

        HttpResponseMessage response = await ApiJson.PostAction(_client, gameId, """{ "type": "Pass", "player": "Two" }""");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("not your turn", await response.Content.ReadAsStringAsync());
        GameView view = await ApiJson.GetView(_client, gameId);
        Assert.False(view.Players[1].HasPassed);
    }

    [Fact]
    public async Task An_unknown_action_type_is_400()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        HttpResponseMessage response = await ApiJson.PostAction(_client, gameId, """{ "type": "Explode", "player": "One" }""");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Games_are_independent()
    {
        Guid first = await ApiJson.CreatePresetGame(_client);
        Guid second = await ApiJson.CreatePresetGame(_client);
        await ApiJson.PostAction(_client, first, """{ "type": "KeepHand", "player": "One" }""");

        GameView untouched = await ApiJson.GetView(_client, second);

        Assert.NotEqual(first, second);
        Assert.False(untouched.Players[0].IsReady);
    }
}
