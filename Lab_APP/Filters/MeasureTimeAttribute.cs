namespace Lab_APP.Filters;

using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

public class MeasureTimeAttribute : ActionFilterAttribute
{
    private const string TimerKey = "MeasureTime";

    public override void OnActionExecuting(
        ActionExecutingContext context)
    {
        context.HttpContext.Items[TimerKey] = Stopwatch.StartNew();
    }

    public override void OnActionExecuted(
        ActionExecutedContext context)
    {
        if (context.HttpContext.Items[TimerKey] is Stopwatch stopwatch)
        {
            stopwatch.Stop();

            context.HttpContext.Response.Headers["X-Action-Ms"] =
                stopwatch.Elapsed.TotalMilliseconds.ToString("F2");
        }
    }
}