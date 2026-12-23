using Lab_APP.Filters;
using Lab_APP.Models;
using Lab_APP.Services;
using Microsoft.AspNetCore.Mvc;
using IBookService = Lab_APP.Services.IBookService;
using Microsoft.AspNetCore.Authorization;

namespace Lab_APP.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[MeasureTime]
public class BookController(IBookService service) : Controller
{
// Lista książek z paginacją i wyszukiwaniem
public async Task<IActionResult> Index(int page = 1, string? search = null)
{
var result = await service.GetPageAsync(page, 5, search);

    ViewBag.Search = search;

    return View(result);
}

// Szczegóły książki
public async Task<IActionResult> Details(int id)
{
    var book = await service.GetByIdAsync(id);

    if (book == null)
        return NotFound();

    return View(book);
}

// Formularz dodawania
[HttpGet][Authorize]
public IActionResult Create()
{
    return View();
}

// Zapis nowej książki
[HttpPost][Authorize]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(BookFormViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    if (await service.IsIsbnTakenAsync(model.Isbn))
    {
        ModelState.AddModelError(nameof(model.Isbn),
            "Książka o takim numerze ISBN już istnieje.");

        return View(model);
    }

    var book = new Book
    {
        Title = model.Title,
        Isbn = model.Isbn,
        Author = model.Author,
        Price = model.Price,
        NumPages = model.NumPages,
        PublicationDate = model.PublicationDate
    };

    await service.CreateAsync(book);

    TempData["Success"] = "Book created successfully.";

    return RedirectToAction(nameof(Index));
}

// Formularz edycji
[HttpGet][Authorize(Roles = "Admin")]
public async Task<IActionResult> Edit(int id)
{
    var book = await service.GetByIdAsync(id);

    if (book == null)
        return NotFound();

    var model = new BookFormViewModel
    {
        Title = book.Title,
        Isbn = book.Isbn,
        Author = book.Author,
        Price = book.Price,
        NumPages = book.NumPages,
        PublicationDate = book.PublicationDate
    };

    ViewBag.Id = book.Id;

    return View(model);
}

// Zapis zmian
[HttpPost][Authorize(Roles = "Admin")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, BookFormViewModel model)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Id = id;
        return View(model);
    }

    if (await service.IsIsbnTakenAsync(model.Isbn, id))
    {
        ModelState.AddModelError(nameof(model.Isbn),
            "Książka o takim numerze ISBN już istnieje.");

        ViewBag.Id = id;
        return View(model);
    }

    var book = new Book
    {
        Id = id,
        Title = model.Title,
        Isbn = model.Isbn,
        Author = model.Author,
        Price = model.Price,
        NumPages = model.NumPages,
        PublicationDate = model.PublicationDate
    };

    var updated = await service.UpdateAsync(book);

    if (!updated)
        return NotFound();

    TempData["Success"] = "Book updated successfully.";

    return RedirectToAction(nameof(Index));
}

// Potwierdzenie usunięcia
[HttpGet][Authorize(Policy = "CanDeleteBooks")]
public async Task<IActionResult> Delete(int id)
{
    var book = await service.GetByIdAsync(id);

    if (book == null)
        return NotFound();

    return View(book);
}

// Usuwanie książki
[HttpPost, ActionName("Delete")][Authorize(Policy = "CanDeleteBooks")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var deleted = await service.DeleteAsync(id);

    if (!deleted)
        return NotFound();

    TempData["Success"] = "Book deleted successfully.";

    return RedirectToAction(nameof(Index));
}

// Wyszukiwanie książki po ISBN
public async Task<IActionResult> ByIsbn(string isbn)
{
    var result = await service.GetPageAsync(1, 5, isbn);

    var book = result.Items.FirstOrDefault(b =>
        b.Isbn.Replace("-", "") == isbn.Replace("-", ""));

    if (book == null)
        return NotFound();

    return RedirectToAction(nameof(Details), new { id = book.Id });
}

// Dokumentacja
public IActionResult Docs(string? path)
{
    ViewBag.Path = path;
    return View();
}
}