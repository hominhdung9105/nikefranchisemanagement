using Microsoft.AspNetCore.Builder;
using Shared.Common.Middlewares;

namespace Shared.Common.Extensions;

public static class GlobalResponseMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalResponseMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalResponseMiddleware>();
    }
}
