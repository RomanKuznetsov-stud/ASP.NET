public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string ApiKey = "your-secret-api-key";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("X-API-KEY", out var apiKey) || apiKey != ApiKey)
        {
            context.Response.StatusCode = 403; 
            await context.Response.WriteAsync("Invalid or missing API key.");
            return;
        }

        await _next(context);
    }
}