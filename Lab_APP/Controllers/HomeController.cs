using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lab_APP.Models;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Lab_APP.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;

        ViewBag.StatusCode = code;

        ViewBag.ErrorMessage = code switch
        {
            404 => "Nie znaleziono żądanej strony.",
            500 => "Wewnętrzny błąd serwera.",
            403 => "Brak dostępu do zasobu.",
            401 => "Brak autoryzacji.",
            _ => "Wystąpił błąd podczas przetwarzania żądania."
        };

        return View();
    }
    public IActionResult Docs(string? path)
    {
        ViewBag.Path = path;

        return View();
    }

    public IActionResult Routes([FromServices] IActionDescriptorCollectionProvider provider)
    {
        var routes = provider.ActionDescriptors.Items.OfType<ControllerActionDescriptor>()
            .Select(r =>
            {
                return new RoutInfo()
                {
                    Pattern = "/" + (r.AttributeRouteInfo?.Template ?? "konwecjonalna"),
                    Action = r.ActionName,
                    Controller = r.ControllerName,
                    Methods = string.Join(",",
                        r.ActionConstraints?.OfType<HttpMethodActionConstraint>()
                            .SelectMany(c => c.HttpMethods ?? ["*"]) ?? Array.Empty<string>()
                    ),
                    Area = r.RouteValues.TryGetValue("area", out var area) ? area : null
                };
            });
        return View(routes);
    }
    public IActionResult Boom()
    {
        throw new InvalidOperationException("Celowy wyjątek");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}