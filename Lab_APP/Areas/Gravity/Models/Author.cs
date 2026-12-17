using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Areas.Gravity.Models;

public partial class Author
{
    [Key]
    [Display(Name = "ID autora")]
    public int AuthorId { get; set; }

    [Display(Name = "Imię i nazwisko autora")]
    [Required(ErrorMessage = "Podanie autora jest wymagane.")]
    [StringLength(100, ErrorMessage = "Nazwa autora może mieć maksymalnie 100 znaków.")]
    public string? AuthorName { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
