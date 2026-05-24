using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(AppDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        _logger.LogInformation("Отримання списку всіх замовлень");
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        _logger.LogInformation("Отримання замовлення з ID: {OrderId}", id);
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        _logger.LogInformation("Створення нового замовлення для клієнта: {CustomerId}", order.CustomerId);
        order.TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateOrderStatusAsync(int id, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _logger.LogInformation("Оновлення статусу замовлення {OrderId} на {Status}", id, status);
            order.Status = status;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteOrderAsync(int id)
    {
        var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
        if (order != null)
        {
            _logger.LogInformation("Видалення замовлення: {OrderId}", id);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }
}
