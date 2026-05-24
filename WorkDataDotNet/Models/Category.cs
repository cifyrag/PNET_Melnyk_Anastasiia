using System.ComponentModel.DataAnnotations;

namespace WorkDataDotNet.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва категорії обов'язкова")]
    [StringLength(100)]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
