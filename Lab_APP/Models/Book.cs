using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Models;

public class Book
{
    public int Id { get; set; }
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    public DateTime? PublicationDate { get; set; }

    public int NumPages { get; set; }

    public decimal Price { get; set; }

    public string? Publisher { get; set; }        // tymczasowo tekst; w Lab 5 zamienimy na relację N:M (model wzorowany na bazie gravity.db)
}

