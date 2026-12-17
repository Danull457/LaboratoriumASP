using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Areas.Gravity.Models;

public partial class Publisher
{
    [Key]
    [Display(Name = "ID wydawcy")]
    public int PublisherId { get; set; }

    [Display(Name = "Nazwa wydawcy")]
    [Required(ErrorMessage = "Podanie nazwy wydawcy jest wymagane.")]
    [StringLength(100, ErrorMessage = "Nazwa wydawcy może mieć maksymalnie 100 znaków.")]
    public string? PublisherName { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
