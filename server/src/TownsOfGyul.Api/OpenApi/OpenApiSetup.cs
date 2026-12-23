namespace TownsOfGyul.Api.OpenApi;

// OpenAPI document at /openapi/v1.json and a Swagger UI page at /swagger (Development only).
public static class OpenApiSetup
{
    private const string DocumentPath = "/openapi/v1.json";

    public static IServiceCollection AddGameOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi();
        return services;
    }

    public static WebApplication MapGameOpenApi(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapGet("/swagger", ServeSwaggerPage).ExcludeFromDescription();
        return app;
    }

    private static IResult ServeSwaggerPage()
    {
        string html = SwaggerPage.Html(DocumentPath);
        return Results.Content(html, "text/html");
    }
}
