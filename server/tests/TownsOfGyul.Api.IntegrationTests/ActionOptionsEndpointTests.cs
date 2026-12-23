using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Api.IntegrationTests.Support;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Options;

namespace TownsOfGyul.Api.IntegrationTests;

public sealed class ActionOptionsEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ActionOptionsEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<ActionOptionsView> GetOptions(Guid gameId, PlayerId seat)
    {
        ActionOptionsView? options = await _client.GetFromJsonAsync<ActionOptionsView>($"/api/games/{gameId}/options?seat={seat}", ApiJson.Options);
        return options!;
    }

    [Fact]
    public async Task Setup_OffersKeepHandAndMulligan()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        ActionOptionsView options = await GetOptions(gameId, PlayerId.One);

        Assert.Equal(PlayerId.One, options.Seat);
        Assert.Equal(new[] { ActionKind.KeepHand, ActionKind.Mulligan }, options.Options.Select(option => option.Kind));
        Assert.All(options.Options, option => Assert.True(option.Available));
    }

    [Fact]
    public async Task Options_UseTheWireFormat()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        string json = await _client.GetStringAsync($"/api/games/{gameId}/options?seat=One");

        Assert.Contains("\"kind\":\"KeepHand\"", json);
        Assert.Contains("\"cost\":{\"gold\":0,\"common\":0,\"rare\":0}", json);
        Assert.DoesNotContain("probe", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Options_WithoutASeat_AreABadRequest()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        HttpResponseMessage response = await _client.GetAsync($"/api/games/{gameId}/options");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Options_ForAnUnknownGame_AreNotFound()
    {
        HttpResponseMessage response = await _client.GetAsync($"/api/games/{Guid.NewGuid()}/options?seat=One");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Activation_TheWaitingSeat_GetsTheEnginesReason()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        await ApiJson.PostAction(_client, gameId, """{"type":"KeepHand","player":"One"}""");
        await ApiJson.PostAction(_client, gameId, """{"type":"KeepHand","player":"Two"}""");
        GameView view = await ApiJson.GetView(_client, gameId);

        ActionOptionsView waiting = await GetOptions(gameId, view.ActivePlayer.Opponent());

        Assert.All(waiting.Options, option =>
        {
            Assert.False(option.Available);
            Assert.Equal("It is not your turn.", option.Reason);
        });
    }

    // A client that only ever sends what the options offer plays whole games without one refusal.
    [Theory]
    [InlineData(3)]
    [InlineData(11)]
    public async Task RandomBot_UsingOnlyOfferedOptions_PlaysAGameToTheEnd(int seed)
    {
        Random random = new Random(seed);
        Guid gameId = await ApiJson.CreatePresetGame(_client);
        GameView view = await ApiJson.GetView(_client, gameId);
        int steps = 0;

        while (view.Outcome is null)
        {
            Assert.True(steps < 3000, "The game did not end.");
            PlayerId seat = SeatToAct(view);
            ActionOptionView[] available = (await GetOptions(gameId, seat)).Options.Where(option => option.Available).ToArray();
            Assert.NotEmpty(available);

            ActionOptionView chosen = available[random.Next(available.Length)];
            HttpResponseMessage response = await ApiJson.PostAction(_client, gameId, ToRequestJson(seat, chosen));
            Assert.True(response.IsSuccessStatusCode, $"{chosen.Kind} was offered but refused: {await response.Content.ReadAsStringAsync()}");

            view = await ApiJson.GetView(_client, gameId);
            steps++;
        }

        Assert.Equal(TurnPhase.GameOver, view.Phase);
    }

    private static PlayerId SeatToAct(GameView view)
    {
        if (view.Phase == TurnPhase.Setup)
        {
            PlayerView notReady = view.Players.First(player => !player.IsReady);
            return notReady.Id;
        }

        return view.ActivePlayer;
    }

    // The simplest request for an option: X = 0, the first production option, the first legal targets.
    private static string ToRequestJson(PlayerId seat, ActionOptionView option)
    {
        Dictionary<string, object?> body = new Dictionary<string, object?>
        {
            ["type"] = RequestType(option.Kind),
            ["player"] = seat.ToString()
        };

        switch (option.Kind)
        {
            case ActionKind.Mulligan:
                body["returnedCardIds"] = Array.Empty<Guid>();
                break;
            case ActionKind.Activate:
                body["cardId"] = option.CardId;
                body["targetIds"] = FirstPicks(option.Targets);
                break;
            case ActionKind.Play:
                body["handCardId"] = option.CardId;
                body["targetIds"] = FirstPicks(option.Targets);
                break;
            case ActionKind.Place:
                body["handCardId"] = option.CardId;
                body["replacedBuildingId"] = option.ReplacedBuildingId;
                break;
            case ActionKind.Reveal:
                body["buildingId"] = option.CardId;
                break;
        }

        return JsonSerializer.Serialize(body);
    }

    private static string RequestType(ActionKind kind)
    {
        switch (kind)
        {
            case ActionKind.Activate:
                return "ActivateCard";
            case ActionKind.Play:
                return "PlayCard";
            case ActionKind.Place:
                return "AddOrReplaceBuilding";
            case ActionKind.Reveal:
                return "RevealBuilding";
            default:
                return kind.ToString();
        }
    }

    private static Guid[] FirstPicks(TargetChoiceView? targets)
    {
        if (targets is null || targets.CountKind != TargetCountKind.Exactly)
        {
            return Array.Empty<Guid>();
        }

        return targets.LegalTargetIds.Take(targets.Count).ToArray();
    }
}
