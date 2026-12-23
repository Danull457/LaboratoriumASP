using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lab_APP.Areas.Admin.Controllers;

[Area("Admin")][Authorize(Policy = "AdminOnly")]
public class AuthorsController : Controller
{
    private static List<string> authors = new List<string>
    {
        "Adam Mickiewicz",
        "Henryk Sienkiewicz",
        "Juliusz Słowacki"
    };

    public IActionResult Index()
    {
        return View(authors);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            authors.Add(name);
        }

        return RedirectToAction("Index");
    }
}