using System.Text.Json;
using System.Text.Json.Serialization;

namespace TownsOfGyul.Api.Json;

// One wire format for controllers and for the OpenAPI document, so the schema never drifts from the API.
public static class ApiJsonOptions
{
    public static void Configure(JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        // Enum names as written in C# ("One", "Activation", "II"), matching the seed JSON.
        options.Converters.Add(new JsonStringEnumConverter());
        // Numbers are numbers: "5" is rejected, and the schema says plain integer.
        options.NumberHandling = JsonNumberHandling.Strict;
        // Lets the "type" discriminator of an action body appear anywhere in the object.
        options.AllowOutOfOrderMetadataProperties = true;
    }
}
