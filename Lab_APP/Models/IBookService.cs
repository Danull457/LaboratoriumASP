using Microsoft.EntityFrameworkCore;

namespace Lab_APP.Models;

public interface IBookService 
{
    IEnumerable<Book> GetBooks();
    Book? FindById(int id);
    void CreateBook(Book book);
    void UpdateBook(Book book);
    void DeleteBook(int id);
}