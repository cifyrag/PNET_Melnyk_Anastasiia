using System.ComponentModel.DataAnnotations;

namespace WorkDataDotNet.Models;

public class Review
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Книга")]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Required]
    [Display(Name = "Клієнт")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "Оцінка має бути від 1 до 5")]
    [Display(Name = "Оцінка")]
    public int Rating { get; set; }

    [StringLength(2000)]
    [Display(Name = "Коментар")]
    public string? Comment { get; set; }

    [Display(Name = "Дата відгуку")]
    public DateTime ReviewDate { get; set; } = DateTime.Now;
}
