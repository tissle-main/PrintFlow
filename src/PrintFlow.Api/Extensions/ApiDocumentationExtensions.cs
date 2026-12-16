using Scalar.AspNetCore;

namespace PrintFlow.Api.Extensions;

internal static class ApiDocumentationExtensions
{
    private const string OpenApiDocumentPath = "/openapi/v1.json";

    public static WebApplication MapApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(static options =>
        {
            options.SwaggerEndpoint(OpenApiDocumentPath, "PrintFlow API v1");
            options.DocumentTitle = "PrintFlow API";
        });
        app.MapScalarApiReference(static options =>
        {
            options.WithTitle("PrintFlow API");
        });
        return app;
    }
}