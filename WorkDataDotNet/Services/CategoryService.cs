using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public class CategoryService : ICrudService<Category>
{
    private readonly AppDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(AppDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        _logger.LogInformation("Отримання списку категорій");
        return await _context.Categories.Include(c => c.Books).OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.Include(c => c.Books).FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> CreateAsync(Category entity)
    {
        _logger.LogInformation("Створення категорії: {Name}", entity.Name);
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Category entity)
    {
        _context.Categories.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
