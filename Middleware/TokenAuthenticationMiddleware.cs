namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ValidToken = "techhive-secret-token";

    public TokenAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkipAuthentication(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var token = context.Request.Headers["Authorization"].FirstOrDefault();

        if (token != $"Bearer {ValidToken}")
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: Invalid or missing token.");
            return;
        }

        await _next(context);
    }

    private static bool ShouldSkipAuthentication(PathString path)
    {
        return path == "/" ||
               path.StartsWithSegments("/swagger") ||
               path.StartsWithSegments("/v1/swagger.json") ||
               path.StartsWithSegments("/favicon.ico");
    }
}