using System.Text.Json;
using TownsOfGyul.Api.IntegrationTests.Support;
using TownsOfGyul.Api.OpenApi;

namespace TownsOfGyul.Api.IntegrationTests;

// The OpenAPI document describes the real wire format; Phase 3's typed client is built from it.
public sealed class OpenApiDocumentTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public OpenApiDocumentTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Swagger UI below 5.36.0 renders int32 examples in a 3.1 document as 2^30, which looks like real data.
    [Fact]
    public async Task The_swagger_page_uses_a_ui_version_with_sane_integer_samples()
    {
        string page = await _client.GetStringAsync("/swagger");
        Version used = Version.Parse(SwaggerPage.UiVersion);

        Assert.True(used >= new Version(5, 36, 0), $"Swagger UI {used} samples int32 as 1073741824.");
        Assert.Contains($"swagger-ui-dist@{SwaggerPage.UiVersion}/", page);
    }

    [Fact]
    public async Task Numbers_are_documented_as_plain_integers()
    {
        JsonElement gold = (await Schemas()).GetProperty("ResourceView").GetProperty("properties").GetProperty("gold");

        Assert.Equal("integer", gold.GetProperty("type").GetString());
        Assert.False(gold.TryGetProperty("pattern", out _));
    }

    [Fact]
    public async Task Enums_are_documented_as_the_names_sent_on_the_wire()
    {
        JsonElement playerId = (await Schemas()).GetProperty("PlayerId");
        string[] values = playerId.GetProperty("enum").EnumerateArray().Select(value => value.GetString()!).ToArray();

        Assert.Equal(new[] { "One", "Two" }, values);
    }

    [Fact]
    public async Task A_number_sent_as_a_string_is_rejected()
    {
        Guid gameId = await ApiJson.CreatePresetGame(_client);

        HttpResponseMessage response = await ApiJson.PostAction(_client, gameId, $$"""{ "type": "PlayCard", "player": "One", "handCardId": "{{Guid.NewGuid()}}", "x": "2" }""");

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<JsonElement> Schemas()
    {
        string json = await _client.GetStringAsync("/openapi/v1.json");
        JsonDocument document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("components").GetProperty("schemas");
    }
}
