using UnitConversion.Api.Middlewares;

namespace UnitConversion.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder
        UseGlobalExceptionMiddleware(
            this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();

        return app;
    }
}