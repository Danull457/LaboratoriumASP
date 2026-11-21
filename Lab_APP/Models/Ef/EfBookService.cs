namespace Lab_APP.Models.Ef;

public class EfBookService(AppDbContext context): IBookService
{
    public IEnumerable<Book> GetBooks()
    {
       return context.Books;
    }

    public Book? FindById(int id)
    {
        return context.Books.FirstOrDefault(b => b.Id == id);
    }

    public void CreateBook(Book book)
    {
        context.Books.Add(book);
        context.SaveChanges();
    }

    public void UpdateBook(Book book)
    {
        context.Books.Update(book);
        context.SaveChanges();
    }

    public void DeleteBook(int id)
    {
        var book = context.Books.FirstOrDefault(b => b.Id ==id);
        if (book == null)
        {
            return;
        }
        context.Books.Remove(book);
        context.SaveChanges();
    }
}