using Lab_APP.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_APP.Controllers;

public class BookController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(BookStoreMemory.Books);
    }
}