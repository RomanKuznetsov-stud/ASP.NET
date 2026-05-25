public class CustomMiddleware
{
    private readonly RequestDelegate _next;
    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Query.Keys.Any(key => key.Contains("custom")))
        {
            await context.Response.WriteAsync("Custom middleware!");
        }
        else
        {
            await _next(context);
        }
    }
}