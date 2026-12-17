using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Areas.Gravity.Models;

public partial class BookLanguage
{
    [Key]
    [Display(Name = "ID języka")]
    public int LanguageId { get; set; }

    [Display(Name = "Kod języka")]
    [Required(ErrorMessage = "Podanie kodu języka jest wymagane.")]
    [StringLength(10, ErrorMessage = "Kod języka może mieć maksymalnie 10 znaków.")]
    public string? LanguageCode { get; set; }

    [Display(Name = "Nazwa języka")]
    [Required(ErrorMessage = "Podanie nazwy języka jest wymagane.")]
    [StringLength(100, ErrorMessage = "Nazwa języka może mieć maksymalnie 100 znaków.")]
    public string? LanguageName { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
