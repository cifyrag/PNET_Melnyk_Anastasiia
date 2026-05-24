using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public class CustomerService : ICrudService<Customer>
{
    private readonly AppDbContext _context;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(AppDbContext context, ILogger<CustomerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        _logger.LogInformation("Отримання списку клієнтів");
        return await _context.Customers.OrderBy(c => c.LastName).ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Orders)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer> CreateAsync(Customer entity)
    {
        _logger.LogInformation("Створення клієнта: {Name}", entity.FullName);
        _context.Customers.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Customer entity)
    {
        _context.Customers.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
