using SupplementStore.API.Middleware;

namespace SupplementStore.API.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder
        UseGlobalExceptionMiddleware(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<
            GlobalExceptionMiddleware>();
    }
}