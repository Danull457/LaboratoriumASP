using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _log;

    public GlobalExceptionFilter(
        ILogger<GlobalExceptionFilter> log)
    {
        _log = log;
    }

    public void OnException(ExceptionContext context)
    {
        _log.LogError(
            context.Exception,
            "Wystąpił nieobsłużony wyjątek."
        );

        context.ExceptionHandled = true;

        // Dla API zwracamy ProblemDetails
        if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = 500,
                Title = "Wewnętrzny błąd serwera",
                Detail = "Wystąpił nieoczekiwany błąd."
            })
            {
                StatusCode = 500
            };
        }
        else
        {
            // Dla MVC zwracamy widok Error
            context.Result = new ViewResult
            {
                ViewName = "Error",
                StatusCode = 500
            };
        }
    }
}