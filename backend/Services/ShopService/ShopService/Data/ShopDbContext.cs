using ShopService.Models;
using Microsoft.EntityFrameworkCore;

namespace ShopService.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {
    }

    public DbSet<Shop> Shops => Set<Shop>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shop>()
            .HasKey(s => s.Id);

        modelBuilder.Entity<Shop>()
            .HasIndex(s => s.OwnerId);

        modelBuilder.Entity<Shop>()
            .Property(s => s.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
