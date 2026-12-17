using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BookStore.Web.Gravity.Data;
using Lab_APP.Areas.Gravity.Models;

namespace Lab_APP.Areas.Gravity.Controllers
{
    [Area("Gravity")]
    public class BooksController : Controller
    {
        private readonly GravityContext _context;

        public BooksController(GravityContext context)
        {
            _context = context;
        }

        // GET: Gravity/Books
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 5;

            var books = _context.Book
                .Include(b => b.Language)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title!.Contains(searchString));
            }

            int totalBooks = await books.CountAsync();

            var result = await books
                .OrderBy(b => b.BookId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalBooks / (double)pageSize);
            ViewBag.SearchString = searchString;

            return View(result);
        }

        // GET: Gravity/Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Language)
                .Include(b => b.Publisher)
                .Include(b => b.Authors)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Gravity/Books/Create
        public IActionResult Create()
        {
            ViewData["LanguageId"] = new SelectList(_context.Set<BookLanguage>(), "LanguageId", "LanguageId");
            ViewData["PublisherId"] = new SelectList(_context.Set<Publisher>(), "PublisherId", "PublisherId");
            return View();
        }

        // POST: Gravity/Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Set<BookLanguage>(), "LanguageId", "LanguageId", book.LanguageId);
            ViewData["PublisherId"] = new SelectList(_context.Set<Publisher>(), "PublisherId", "PublisherId", book.PublisherId);
            return View(book);
        }

        // GET: Gravity/Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            ViewData["LanguageId"] = new SelectList(_context.Set<BookLanguage>(), "LanguageId", "LanguageId", book.LanguageId);
            ViewData["PublisherId"] = new SelectList(_context.Set<Publisher>(), "PublisherId", "PublisherId", book.PublisherId);
            return View(book);
        }

        // POST: Gravity/Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] Book book)
        {
            if (id != book.BookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.BookId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Set<BookLanguage>(), "LanguageId", "LanguageId", book.LanguageId);
            ViewData["PublisherId"] = new SelectList(_context.Set<Publisher>(), "PublisherId", "PublisherId", book.PublisherId);
            return View(book);
        }

        // GET: Gravity/Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Language)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Gravity/Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Book
                .Include(b => b.OrderLines)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            if (book.OrderLines.Any())
            {
                TempData["ErrorMessage"] =
                    "Nie można usunąć książki, ponieważ jest powiązana z zamówieniami.";

                return RedirectToAction(nameof(Index));
            }

            _context.Book.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.BookId == id);
        }
    }
}
