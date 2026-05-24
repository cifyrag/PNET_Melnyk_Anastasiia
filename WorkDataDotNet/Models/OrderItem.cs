using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkDataDotNet.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Замовлення")]
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [Required]
    [Display(Name = "Книга")]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Required]
    [Range(1, 1000, ErrorMessage = "Кількість має бути від 1 до 1000")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Ціна за одиницю")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Сума")]
    public decimal Subtotal => Quantity * UnitPrice;
}
