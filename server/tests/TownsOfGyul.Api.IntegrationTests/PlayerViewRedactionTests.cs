using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Api.IntegrationTests.Support;

namespace TownsOfGyul.Api.IntegrationTests;

// Hidden information never leaves the server (PLAN.md Phase 2).
public sealed class PlayerViewRedactionTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public PlayerViewRedactionTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task A_seat_sees_its_own_hand_but_not_the_opponents()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        GameView view = await ApiJson.GetView(_client, gameId, "One");

        Assert.Equal(6, view.Players[0].Hand!.Count);
        Assert.Null(view.Players[1].Hand);
        Assert.Equal(6, view.Players[1].HandCount);
    }

    [Fact]
    public async Task A_spectator_sees_neither_hand()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        GameView view = await ApiJson.GetView(_client, gameId);

        Assert.Null(view.Viewer);
        Assert.All(view.Players, player => Assert.Null(player.Hand));
    }

    [Fact]
    public async Task Opponent_face_down_buildings_hide_what_they_are_but_not_their_level()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        GameView view = await ApiJson.GetView(_client, gameId, "Two");
        IEnumerable<BuildingView> theirs = view.Players[0].Buildings;
        IEnumerable<BuildingView> mine = view.Players[1].Buildings;

        Assert.All(theirs.Where(building => !building.IsFaceUp), building => Assert.Null(building.DefinitionId));
        Assert.All(theirs.Where(building => building.IsFaceUp), building => Assert.NotNull(building.DefinitionId));
        Assert.All(mine, building => Assert.NotNull(building.DefinitionId));
        Assert.Equal(7, theirs.Count(building => building.DefinitionId is null));
    }

    // Checks the raw JSON too, so a new DTO field can't leak the hand by accident.
    [Fact]
    public async Task The_opponents_hand_card_ids_are_not_anywhere_in_the_response()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        GameView ownerView = await ApiJson.GetView(_client, gameId, "Two");
        Guid[] hiddenIds = ownerView.Players[1].Hand!.Select(card => card.InstanceId).ToArray();

        string json = await _client.GetStringAsync($"/api/games/{gameId}?seat=One");

        Assert.All(hiddenIds, id => Assert.DoesNotContain(id.ToString(), json));
    }
}
