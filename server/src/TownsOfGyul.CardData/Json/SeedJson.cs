using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TownsOfGyul.CardData.Json;

// One set of JSON options for both seed files, so the converter and the loader always agree.
public static class SeedJson
{
    public static JsonSerializerOptions Options { get; } = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true,
            IndentSize = 2,
            // A typo in hand-authored JSON fails loudly instead of being silently dropped.
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            AllowOutOfOrderMetadataProperties = true,
            // Keeps apostrophes readable ("Hunter's lodge") instead of '.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // Enum names as written in C# (e.g. "II", "OnActivate"), never renamed.
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
