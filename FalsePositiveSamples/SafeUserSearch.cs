using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApi.FalsePositiveSamples;

// Safe despite using FromSqlRaw: constant SQL plus EF Core parameter binding.
public sealed class SafeUserSearch(AppDbContext db)
{
    public Task<List<User>> SearchAsync(string searchTerm, CancellationToken ct)
    {
        const string sql = "SELECT * FROM Users WHERE Name = {0}";
        return db.Users.FromSqlRaw(sql, searchTerm).ToListAsync(ct);
    }
}

// Illustrative types only; use your existing types if adding to the main project.
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
public sealed class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
