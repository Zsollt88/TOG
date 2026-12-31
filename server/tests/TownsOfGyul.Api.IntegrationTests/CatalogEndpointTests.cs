using System.Net;
using System.Net.Http.Json;
using TownsOfGyul.Api.Contracts.Cards;
using TownsOfGyul.Api.IntegrationTests.Support;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Api.IntegrationTests;

public sealed class CatalogEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public CatalogEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Towns_lists_both_towns()
    {
        string[]? towns = await _client.GetFromJsonAsync<string[]>("/api/towns", ApiJson.Options);

        Assert.Equal(new[] { "8th", "Ice Tusk" }, towns);
    }

    [Fact]
    public async Task Cards_can_be_filtered_by_town()
    {
        CardDefinitionView[]? all = await _client.GetFromJsonAsync<CardDefinitionView[]>("/api/cards", ApiJson.Options);
        CardDefinitionView[]? iceTusk = await _client.GetFromJsonAsync<CardDefinitionView[]>("/api/cards?town=Ice%20Tusk", ApiJson.Options);

        Assert.Equal(45, all!.Length);
        Assert.Equal(23, iceTusk!.Length);
        Assert.All(iceTusk, card => Assert.Equal("Ice Tusk", card.TownId));
    }

    [Fact]
    public async Task A_card_carries_its_printed_text_cost_and_pending_flag()
    {
        CardDefinitionView? engineer = await _client.GetFromJsonAsync<CardDefinitionView>("/api/cards/engineer", ApiJson.Options);
        CardDefinitionView? workHarder = await _client.GetFromJsonAsync<CardDefinitionView>("/api/cards/work%20harder", ApiJson.Options);

        Assert.Equal(CardCategory.Person, engineer!.Category);
        Assert.Equal(new CostView(1, 1, 0, null), engineer.PlayCost);
        Assert.False(engineer.Pending);
        Assert.Equal(new CostView(0, 0, 0, ResourceKind.Common), workHarder!.PlayCost);
        Assert.False(workHarder.Pending);
    }

    [Fact]
    public async Task An_unknown_card_is_404()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/cards/dragon");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task The_openapi_document_and_swagger_page_are_served_in_development()
    {
        HttpResponseMessage document = await _client.GetAsync("/openapi/v1.json");
        HttpResponseMessage page = await _client.GetAsync("/swagger");

        Assert.Equal(HttpStatusCode.OK, document.StatusCode);
        Assert.Contains("/api/games", await document.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
    }
}
