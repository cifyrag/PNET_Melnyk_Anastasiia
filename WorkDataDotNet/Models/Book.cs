using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkDataDotNet.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва книги обов'язкова")]
    [StringLength(200)]
    [Display(Name = "Назва")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN обов'язковий")]
    [StringLength(13)]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ціна обов'язкова")]
    [Range(0.01, 99999.99, ErrorMessage = "Ціна має бути від 0.01 до 99999.99")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Ціна")]
    public decimal Price { get; set; }

    [Display(Name = "Дата публікації")]
    [DataType(DataType.Date)]
    public DateTime? PublishedDate { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
    [Display(Name = "Кількість на складі")]
    public int StockQuantity { get; set; }

    [Required]
    [Display(Name = "Автор")]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    [Required]
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
