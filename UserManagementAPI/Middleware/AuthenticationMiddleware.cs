namespace UserManagementAPI.Middleware;

/// <summary>
/// Token-based authentication middleware.
/// Validates the "Authorization: Bearer {token}" header on every request.
/// Returns 401 Unauthorized for missing or invalid tokens so that
/// unauthenticated clients cannot reach any controller endpoint.
/// Registered after error handling (so auth errors are caught) but
/// before logging (so the final status code reflects the auth decision).
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public AuthenticationMiddleware(
        RequestDelegate next,
        ILogger<AuthenticationMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow health-check / swagger paths without a token
        var path = context.Request.Path.Value ?? string.Empty;
        if (path.StartsWith("/health", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        if (!TryExtractToken(context, out var token) || !IsValidToken(token!))
        {
            _logger.LogWarning("Unauthorized request: {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                """{"error":"Unauthorized. A valid Bearer token is required.","statusCode":401}""");
            return;
        }

        await _next(context);
    }

    private static bool TryExtractToken(HttpContext context, out string? token)
    {
        token = null;
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        if (authHeader is null || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return false;

        token = authHeader["Bearer ".Length..].Trim();
        return !string.IsNullOrEmpty(token);
    }

    private bool IsValidToken(string token)
    {
        // In production replace this with JWT validation (e.g. AddJwtBearer).
        // For this exercise we accept any token listed in configuration.
        var validToken = _configuration["Auth:Token"];
        return !string.IsNullOrEmpty(validToken) && token == validToken;
    }
}

public static class AuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder app) =>
        app.UseMiddleware<AuthenticationMiddleware>();
}
