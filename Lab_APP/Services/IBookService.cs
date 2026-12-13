using Lab_APP.Models;

namespace Lab_APP.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();

    Task<Book?> GetByIdAsync(int id);

    Task<Book> CreateAsync(Book book);

    Task<bool> UpdateAsync(Book book);

    Task<bool> DeleteAsync(int id);

    Task<bool> IsIsbnTakenAsync(string isbn, int? excludeId = null);

    Task<PagedResult<Book>> GetPageAsync(
        int page,
        int pageSize,
        string? search = null);
}