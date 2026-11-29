namespace AiDocumentManager.Api.Security;

internal static class SecurityHeadersMiddleware
{
    private const string ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; " +
        "font-src 'self'; connect-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'";

    private const string ApprovalPagePath = "/connect/approve";
    private const string ClaudeReturnAddresses = " https://claude.ai http://localhost:* http://127.0.0.1:*";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;

            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            headers["Content-Security-Policy"] = context.Request.Path.StartsWithSegments(ApprovalPagePath)
                ? ContentSecurityPolicy + ClaudeReturnAddresses
                : ContentSecurityPolicy;

            await next();
        });
    }
}
