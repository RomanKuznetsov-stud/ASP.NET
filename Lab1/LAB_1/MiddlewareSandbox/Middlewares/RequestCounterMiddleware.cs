public class RequestCounterMiddleware
{
    private readonly RequestDelegate _next;
    private static int _requestCount = 0;
    public RequestCounterMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path == "/favicon.ico")
        {
            await _next(context);
            return;
        }
        _requestCount++;
        await context.Response.WriteAsync($"The amount of processed requests is {_requestCount}.");
    }
}