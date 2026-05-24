using Microsoft.EntityFrameworkCore;
using Serilog;
using WorkDataDotNet.Components;
using WorkDataDotNet.Data;
using WorkDataDotNet.Models;
using WorkDataDotNet.Services;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Запуск застосунку WorkDataDotNet");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();
    
    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();
    
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
    builder.Services.AddScoped<IBookService, BookService>();
    builder.Services.AddScoped<IOrderService, OrderService>();
    builder.Services.AddScoped<ICrudService<Author>, AuthorService>();
    builder.Services.AddScoped<ICrudService<Category>, CategoryService>();
    builder.Services.AddScoped<ICrudService<Customer>, CustomerService>();
    builder.Services.AddScoped<ICrudService<Review>, ReviewService>();

    var app = builder.Build();
    
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        app.UseHsts();
    }

    app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
    app.UseHttpsRedirection();
    app.UseSerilogRequestLogging();
    app.UseAntiforgery();

    app.MapStaticAssets();
    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Застосунок завершився з помилкою");
}
finally
{
    Log.CloseAndFlush();
}
