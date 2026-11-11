namespace Lab_APP.Models;

public class RequestCounterMiddleware
{
    private readonly RequestDelegate _next;

    public RequestCounterMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        RequestCounter counter)
    {
        string path = context.Request.Path.Value ?? "/";

        counter.Increment(path);

        await _next(context);
    }
}