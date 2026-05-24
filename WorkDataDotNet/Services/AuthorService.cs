using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public class AuthorService : ICrudService<Author>
{
    private readonly AppDbContext _context;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(AppDbContext context, ILogger<AuthorService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Author>> GetAllAsync()
    {
        _logger.LogInformation("Отримання списку авторів");
        return await _context.Authors.Include(a => a.Books).OrderBy(a => a.LastName).ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Author> CreateAsync(Author entity)
    {
        _logger.LogInformation("Створення автора: {Name}", entity.FullName);
        _context.Authors.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Author entity)
    {
        _logger.LogInformation("Оновлення автора: {Id}", entity.Id);
        _context.Authors.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author != null)
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }
    }
}
