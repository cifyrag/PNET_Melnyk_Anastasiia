using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllOrdersAsync();
    Task<Order?> GetOrderByIdAsync(int id);
    Task<Order> CreateOrderAsync(Order order);
    Task UpdateOrderStatusAsync(int id, OrderStatus status);
    Task DeleteOrderAsync(int id);
}
