using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Gravity.Models;

[ModelMetadataType(typeof(BookMetadata))]
public partial class Book
{
}

public class BookMetadata
{
    [Display(Name = "Tytuł")]
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [StringLength(400, MinimumLength = 2)]
    public string? Title { get; set; }

    [Display(Name = "ISBN-13")]
    [Required]
    public string? Isbn13 { get; set; }

    [Display(Name = "Język")]
    [Required(ErrorMessage = "Wybierz język")]
    public int? LanguageId { get; set; }

    [Display(Name = "Liczba stron")]
    [Range(1, 20000)]
    public int? NumPages { get; set; }

    [Display(Name = "Data wydania")]
    [DataType(DataType.Date)]
    public DateOnly? PublicationDate { get; set; }

    [Display(Name = "Wydawca")]
    public int? PublisherId { get; set; }
}