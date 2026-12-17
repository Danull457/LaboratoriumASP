using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Areas.Gravity.Models;

public partial class Book
{
    [Key]
    [Display(Name = "ID książki")]
    public int BookId { get; set; }
    
    [Display(Name = "Tytuł książki")]
    [Required(ErrorMessage = "Podanie tytułu jest wymagane.")]
    public string? Title { get; set; }

    [Display(Name = "ISBN-13")]
    [StringLength(13, MinimumLength = 13, ErrorMessage = "ISBN musi mieć dokładnie 13 znaków.")]
    public string? Isbn13 { get; set; }

    [Display(Name = "Język")]
    public int? LanguageId { get; set; }

    [Display(Name = "Liczba stron")]
    [Range(1, 10000, ErrorMessage = "Liczba stron musi wynosić od 1 do 10000.")]
    public int? NumPages { get; set; }

    [Display(Name = "Data publikacji")]
    public DateOnly? PublicationDate { get; set; }

    [Display(Name = "Wydawca")]
    public int? PublisherId { get; set; }

    public virtual BookLanguage? Language { get; set; }

    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();

    public virtual Publisher? Publisher { get; set; }

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
}
