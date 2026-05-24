using System.ComponentModel.DataAnnotations;

namespace WorkDataDotNet.Models;

public class Customer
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

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Невірний формат Email")]
    [StringLength(200)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону")]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [Display(Name = "Дата реєстрації")]
    public DateTime RegistrationDate { get; set; } = DateTime.Now;

    [Display(Name = "Повне ім'я")]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
