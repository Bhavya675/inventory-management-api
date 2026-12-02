using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
