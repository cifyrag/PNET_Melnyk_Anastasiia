using System.ComponentModel.DataAnnotations;

namespace WorkDataDotNet.Models;

public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [StringLength(100)]
    [Display(Name = "Ім'я")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    [StringLength(100)]
    [Display(Name = "Прізвище")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Біографія")]
    public string? Bio { get; set; }

    [Display(Name = "Дата народження")]
    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "Повне ім'я")]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
