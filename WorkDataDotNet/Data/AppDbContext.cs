using Microsoft.EntityFrameworkCore;
using WorkDataDotNet.Models;

namespace WorkDataDotNet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(b => b.ISBN).IsUnique();
            entity.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(oi => oi.Book)
                .WithMany(b => b.OrderItems)
                .HasForeignKey(oi => oi.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Програмування", Description = "Книги з програмування" },
            new Category { Id = 2, Name = "Наука", Description = "Наукова література" },
            new Category { Id = 3, Name = "Художня література", Description = "Романи, повісті, оповідання" },
            new Category { Id = 4, Name = "Історія", Description = "Історична література" },
            new Category { Id = 5, Name = "Бізнес", Description = "Книги з бізнесу та економіки" }
        );

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, FirstName = "Роберт", LastName = "Мартін", Bio = "Автор книг з чистого коду", BirthDate = new DateTime(1952, 12, 5) },
            new Author { Id = 2, FirstName = "Мартін", LastName = "Фаулер", Bio = "Автор книг з рефакторингу", BirthDate = new DateTime(1963, 12, 18) },
            new Author { Id = 3, FirstName = "Ерік", LastName = "Еванс", Bio = "Автор Domain-Driven Design", BirthDate = new DateTime(1960, 1, 1) }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Чистий код", ISBN = "9780132350884", Price = 450.00m, StockQuantity = 25, AuthorId = 1, CategoryId = 1, PublishedDate = new DateTime(2008, 8, 1) },
            new Book { Id = 2, Title = "Рефакторинг", ISBN = "9780134757599", Price = 520.00m, StockQuantity = 15, AuthorId = 2, CategoryId = 1, PublishedDate = new DateTime(2018, 11, 20) },
            new Book { Id = 3, Title = "Domain-Driven Design", ISBN = "9780321125217", Price = 580.00m, StockQuantity = 10, AuthorId = 3, CategoryId = 1, PublishedDate = new DateTime(2003, 8, 30) }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FirstName = "Іван", LastName = "Петренко", Email = "ivan@example.com", Phone = "+380501234567", RegistrationDate = new DateTime(2024, 1, 15) },
            new Customer { Id = 2, FirstName = "Марія", LastName = "Коваленко", Email = "maria@example.com", Phone = "+380671234567", RegistrationDate = new DateTime(2024, 2, 20) }
        );
    }
}
