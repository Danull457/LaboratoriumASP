using Lab_APP.Filters;
using Lab_APP.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_APP.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[MeasureTime]
public class BookController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(BookStoreMemory.Books);
    }
    
    [HttpGet("/archive/{year:int}/{month:int:range(1,12)}")]
    public IActionResult Archive(int year, int month)
    {
        // Miesiąc służy tylko do sprawdzenia poprawności trasy.
        // Wyniki filtrujemy wyłącznie po roku.
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year + 1, 1, 1);

        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate >= startDate &&
                        b.PublicationDate < endDate)
            .ToList();

        ViewBag.Year = year;

        return View(books);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        BookStoreMemory.Books.Add(new Book()
        {
            Id = BookStoreMemory.Books.Max(b => b.Id) + 1,
            Title = model.Title,
            Isbn = model.Isbn,
            Author =  model.Author,
            Price = model.Price,
            NumPages =  model.NumPages,
            PublicationDate =  model.PublicationDate,
        });
        TempData["Success"] = "Book created";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year + 1, 1, 1);
        
        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate >= startDate &&
                        b.PublicationDate < endDate)
            .ToList();

        return View("Index", books);
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = BookStoreMemory.Books
            .FirstOrDefault(b => b.Isbn.Replace("-", "") == isbn);

        if (book == null)
        {
            return NotFound();
        }

        return RedirectToAction("Details", new { id = book.Id });
    }
    
    public IActionResult Docs(string? path)
    {
        ViewBag.Path = path;
        return View();
    }
}