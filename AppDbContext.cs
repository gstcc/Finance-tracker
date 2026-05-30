using Microsoft.EntityFrameworkCore;
using Finance_tracker.Models;
namespace Finance_tracker;

public class AppDbContext : DbContext
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Tells EF Core to create a local SQLite file named "fintrack.db"
        optionsBuilder.UseSqlite("Data Source=fintrack.db");
    }
}
