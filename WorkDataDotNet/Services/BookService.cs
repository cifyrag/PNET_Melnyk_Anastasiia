using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly ILogger<BookService> _logger;

    public BookService(AppDbContext context, ILogger<BookService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        _logger.LogInformation("Отримання списку всіх книг");
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        _logger.LogInformation("Отримання книги з ID: {BookId}", id);
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Include(b => b.Reviews)
                .ThenInclude(r => r.Customer)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        _logger.LogInformation("Створення нової книги: {Title}", book.Title);
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task UpdateBookAsync(Book book)
    {
        _logger.LogInformation("Оновлення книги з ID: {BookId}", book.Id);
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _logger.LogInformation("Видалення книги: {Title}", book.Title);
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        _logger.LogInformation("Пошук книг за терміном: {SearchTerm}", searchTerm);
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.Title.Contains(searchTerm) ||
                        b.Author!.LastName.Contains(searchTerm) ||
                        b.ISBN.Contains(searchTerm))
            .ToListAsync();
    }
}
