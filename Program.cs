using InventoryManagementApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=quality-gate-test.db"));

// BLOCKER: CORS allows every origin, method, and header with credentials.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowEverything", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowEverything");
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User { Name = "Alice", Email = "alice@example.test", IsAdmin = false },
            new User { Name = "Bob", Email = "bob@example.test", IsAdmin = true });
        db.SaveChanges();
    }
}

app.Run();
