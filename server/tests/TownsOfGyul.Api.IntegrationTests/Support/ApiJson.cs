using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TownsOfGyul.Api.Contracts.Games;

namespace TownsOfGyul.Api.IntegrationTests.Support;

// Reads and writes bodies the way the server does: camelCase, enums by name.
public static class ApiJson
{
    public static JsonSerializerOptions Options { get; } = CreateOptions();

    public static async Task<Guid> CreatePresetGame(HttpClient client, string townOne = "8th", string townTwo = "Ice Tusk")
    {
        CreateGameRequest request = new CreateGameRequest(new PlayerSetupRequest(townOne), new PlayerSetupRequest(townTwo), Seed: 42);
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/games", request, Options);
        response.EnsureSuccessStatusCode();
        GameCreatedResponse? created = await response.Content.ReadFromJsonAsync<GameCreatedResponse>(Options);
        return created!.GameId;
    }

    public static async Task<GameView> GetView(HttpClient client, Guid gameId, string? seat = null)
    {
        string url = $"/api/games/{gameId}";
        if (seat is not null)
        {
            url += $"?seat={seat}";
        }

        GameView? view = await client.GetFromJsonAsync<GameView>(url, Options);
        return view!;
    }

    // Sends a raw JSON action, so the tests also pin the wire format.
    public static async Task<HttpResponseMessage> PostAction(HttpClient client, Guid gameId, string json)
    {
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        return await client.PostAsync($"/api/games/{gameId}/actions", content);
    }

    private static JsonSerializerOptions CreateOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
