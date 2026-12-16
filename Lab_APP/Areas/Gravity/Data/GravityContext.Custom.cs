using Microsoft.EntityFrameworkCore;
using Lab_APP.Areas.Gravity.Models;

namespace BookStore.Web.Gravity.Data;

public partial class GravityContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().Property(e => e.BookId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Author>().Property(e => e.AuthorId).ValueGeneratedOnAdd();
        modelBuilder.Entity<Publisher>().Property(e => e.PublisherId).ValueGeneratedOnAdd();

        modelBuilder.Entity<BookLanguage>().ToTable("book_language");
        modelBuilder.Entity<BookLanguage>().HasKey(e => e.LanguageId);
        modelBuilder.Entity<BookLanguage>().Property(e => e.LanguageId).ValueGeneratedOnAdd();
        modelBuilder.Entity<CustOrder>().HasKey(e => e.OrderId);
        modelBuilder.Entity<CustomerAddress>()
            .HasKey(e => new { e.CustomerId, e.AddressId });
        modelBuilder.Entity<OrderHistory>()
            .HasKey(e => e.HistoryId);
        modelBuilder.Entity<OrderLine>()
            .HasKey(e => e.LineId);
        modelBuilder.Entity<OrderStatus>()
            .HasKey(e => e.StatusId);
        modelBuilder.Entity<ShippingMethod>().HasKey(e => e.MethodId);
    }

public DbSet<Lab_APP.Areas.Gravity.Models.Book> Book { get; set; } = default!;
}