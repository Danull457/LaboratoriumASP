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
    public class BookLanguageController : Controller
    {
        private readonly GravityContext _context;

        public BookLanguageController(GravityContext context)
        {
            _context = context;
        }

        // GET: Gravity/BookLanguage
        public async Task<IActionResult> Index()
        {
            return View(await _context.BookLanguages.ToListAsync());
        }

        // GET: Gravity/BookLanguage/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLanguage = await _context.BookLanguages
                .FirstOrDefaultAsync(m => m.LanguageId == id);
            if (bookLanguage == null)
            {
                return NotFound();
            }

            return View(bookLanguage);
        }

        // GET: Gravity/BookLanguage/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gravity/BookLanguage/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LanguageId,LanguageCode,LanguageName")] BookLanguage bookLanguage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bookLanguage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bookLanguage);
        }

        // GET: Gravity/BookLanguage/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLanguage = await _context.BookLanguages.FindAsync(id);
            if (bookLanguage == null)
            {
                return NotFound();
            }
            return View(bookLanguage);
        }

        // POST: Gravity/BookLanguage/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LanguageId,LanguageCode,LanguageName")] BookLanguage bookLanguage)
        {
            if (id != bookLanguage.LanguageId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookLanguage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookLanguageExists(bookLanguage.LanguageId))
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
            return View(bookLanguage);
        }

        // GET: Gravity/BookLanguage/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLanguage = await _context.BookLanguages
                .FirstOrDefaultAsync(m => m.LanguageId == id);
            if (bookLanguage == null)
            {
                return NotFound();
            }

            return View(bookLanguage);
        }

        // POST: Gravity/BookLanguage/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bookLanguage = await _context.BookLanguages.FindAsync(id);
            if (bookLanguage != null)
            {
                _context.BookLanguages.Remove(bookLanguage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookLanguageExists(int id)
        {
            return _context.BookLanguages.Any(e => e.LanguageId == id);
        }
    }
}
