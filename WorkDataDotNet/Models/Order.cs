using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkDataDotNet.Models;

public enum OrderStatus
{
    [Display(Name = "Новий")]
    New,
    [Display(Name = "В обробці")]
    Processing,
    [Display(Name = "Відправлений")]
    Shipped,
    [Display(Name = "Доставлений")]
    Delivered,
    [Display(Name = "Скасований")]
    Cancelled
}

public class Order
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Клієнт")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Display(Name = "Дата замовлення")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Загальна сума")]
    public decimal TotalAmount { get; set; }

    [Required]
    [Display(Name = "Статус")]
    public OrderStatus Status { get; set; } = OrderStatus.New;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
