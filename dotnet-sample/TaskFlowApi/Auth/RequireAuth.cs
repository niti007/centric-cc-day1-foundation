using Microsoft.AspNetCore.Http;
using TaskFlowApi.Util;

namespace TaskFlowApi.Auth;

// Mirrors src/routes/auth.ts: a hardcoded bearer-token -> userId lookup.
public static class RequireAuth
{
    private static readonly Dictionary<string, string> ValidTokens = new()
    {
        ["token-u1"] = "u1",
        ["token-u2"] = "u2",
        ["token-u3"] = "u3",
    };

    public static bool TryGetUserId(HttpRequest request, out string? userId)
    {
        userId = null;
        var header = request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.Ordinal))
        {
            return false;
        }

        var token = header["Bearer ".Length..];
        if (!ValidTokens.TryGetValue(token, out var found))
        {
            return false;
        }

        userId = found;
        return true;
    }

    // Endpoint filter equivalent of the Express requireAuth middleware.
    public static async ValueTask<object?> Filter(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var header = context.HttpContext.Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.Ordinal))
        {
            return Results.Json(
                Validate.ErrorEnvelope("UNAUTHENTICATED", "Missing bearer token"),
                statusCode: StatusCodes.Status401Unauthorized);
        }

        if (!TryGetUserId(context.HttpContext.Request, out var userId))
        {
            return Results.Json(
                Validate.ErrorEnvelope("UNAUTHENTICATED", "Invalid bearer token"),
                statusCode: StatusCodes.Status401Unauthorized);
        }

        context.HttpContext.Items["UserId"] = userId;
        return await next(context);
    }

    public static string GetUserId(HttpContext httpContext) => (string)httpContext.Items["UserId"]!;
}
