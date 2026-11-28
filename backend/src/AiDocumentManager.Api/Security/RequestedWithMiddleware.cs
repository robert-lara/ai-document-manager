namespace AiDocumentManager.Api.Security;

internal static class RequestedWithMiddleware
{
    public const string HeaderName = "X-Requested-With";
    public const string HeaderValue = "ai-document-manager";

    private const string ApiPrefix = "/api";

    public static IApplicationBuilder UseRequestedWithCheck(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var isApiWrite = context.Request.Path.StartsWithSegments(ApiPrefix) && !IsSafeMethod(context.Request.Method);

            if (isApiWrite && context.Request.Headers[HeaderName] != HeaderValue)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                return;
            }

            await next();
        });
    }

    private static bool IsSafeMethod(string method)
    {
        return HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);
    }
}
