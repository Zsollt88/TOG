namespace TownsOfGyul.Api.OpenApi;

// A static Swagger UI page over the built-in OpenAPI document; no extra server package needed.
public static class SwaggerPage
{
    private const string UiVersion = "5.17.14";

    public static string Html(string documentPath)
    {
        return $$"""
            <!doctype html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Towns of G'yul API</title>
              <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/swagger-ui-dist@{{UiVersion}}/swagger-ui.css">
            </head>
            <body>
              <div id="swagger-ui"></div>
              <script src="https://cdn.jsdelivr.net/npm/swagger-ui-dist@{{UiVersion}}/swagger-ui-bundle.js"></script>
              <script>SwaggerUIBundle({ url: "{{documentPath}}", dom_id: "#swagger-ui" });</script>
            </body>
            </html>
            """;
    }
}
