using Lab_APP.Models;
using Lab_APP.Models.Ef;
using Microsoft.EntityFrameworkCore;

namespace Lab_APP.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;

public BookService(AppDbContext context)
{
    _context = context;
}

// Pobieranie wszystkich książek
public async Task<List<Book>> GetAllAsync()
{
    return await _context.Books
        .AsNoTracking()
        .OrderBy(b => b.Title)
        .ToListAsync();
}

Task<Book?> IBookService.GetByIdAsync(int id)
{
    return GetByIdAsync(id);
}

Task<Book> IBookService.CreateAsync(Book book)
{
    return CreateAsync(book);
}

Task<bool> IBookService.UpdateAsync(Book book)
{
    return UpdateAsync(book);
}

// Pobieranie książki po ID
Task<List<Book>> IBookService.GetAllAsync()
{
    return GetAllAsync();
}

public async Task<Book?> GetByIdAsync(int id)
{
    return await _context.Books
        .AsNoTracking()
        .FirstOrDefaultAsync(b => b.Id == id);
}

// Dodawanie książki
public async Task<Book> CreateAsync(Book book)
{
    _context.Books.Add(book);
    await _context.SaveChangesAsync();

    return book;
}

// Aktualizacja książki
public async Task<bool> UpdateAsync(Book book)
{
    var existingBook = await _context.Books
        .FirstOrDefaultAsync(b => b.Id == book.Id);

    if (existingBook == null)
        return false;

    existingBook.Title = book.Title;
    existingBook.Isbn = book.Isbn;
    existingBook.Author = book.Author;
    existingBook.PublicationDate = book.PublicationDate;
    existingBook.NumPages = book.NumPages;
    existingBook.Price = book.Price;
    existingBook.Publisher = book.Publisher;

    await _context.SaveChangesAsync();

    return true;
}

// Usuwanie książki
public async Task<bool> DeleteAsync(int id)
{
    var book = await _context.Books.FindAsync(id);

    if (book == null)
        return false;

    _context.Books.Remove(book);
    await _context.SaveChangesAsync();

    return true;
}

// Sprawdzanie, czy ISBN jest już zajęty
public async Task<bool> IsIsbnTakenAsync(string isbn, int? excludeId = null)
{
    return await _context.Books.AnyAsync(b =>
        b.Isbn == isbn &&
        (!excludeId.HasValue || b.Id != excludeId.Value));
}

Task<PagedResult<Book>> IBookService.GetPageAsync(int page, int pageSize, string? search)
{
    return GetPageAsync(page, pageSize, search);
}

// Pobieranie książek z paginacją i wyszukiwaniem
public async Task<PagedResult<Book>> GetPageAsync(
    int page,
    int pageSize,
    string? search = null)
{
    if (page < 1)
        page = 1;

    if (pageSize < 1)
        pageSize = 5;

    var query = _context.Books.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(b =>
            b.Title.Contains(search) ||
            b.Isbn.Contains(search));
    }

    var totalItems = await query.CountAsync();

    var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

    if (totalPages > 0 && page > totalPages)
        page = totalPages;

    var items = await query
        .OrderBy(b => b.Title)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return new PagedResult<Book>
    {
        Items = items,
        Page = page,
        PageSize = pageSize,
        TotalItems = totalItems
    };
}
}