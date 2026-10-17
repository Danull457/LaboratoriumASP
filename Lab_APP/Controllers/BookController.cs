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
}