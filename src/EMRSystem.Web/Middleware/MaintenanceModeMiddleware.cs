using System.Text.Json;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Middleware;

public class MaintenanceModeMiddleware
{
    private readonly RequestDelegate _next;

    public MaintenanceModeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IMaintenanceModeService maintenanceModeService)
    {
        var status = maintenanceModeService.GetStatus();
        if (!status.IsEnabled || IsAllowedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = new
                {
                    code = "MAINTENANCE_MODE",
                    details = status.Reason
                }
            }));
            return;
        }

        context.Response.Redirect("/maintenance");
    }

    private static bool IsAllowedPath(PathString path)
    {
        return path.StartsWithSegments("/maintenance")
            || path.StartsWithSegments("/login")
            || path.StartsWithSegments("/access-denied")
            || path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/css")
            || path.StartsWithSegments("/js")
            || path.StartsWithSegments("/lib")
            || path.StartsWithSegments("/images")
            || path.StartsWithSegments("/favicon.ico")
            || path.StartsWithSegments("/api/system")
            || path.StartsWithSegments("/api/auth");
    }
}
