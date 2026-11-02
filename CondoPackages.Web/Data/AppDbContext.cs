using CondoPackages.Web.Models.Packages;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Package> Packages => Set<Package>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Package>(e =>
        {
            e.Property(p => p.Apartment).IsRequired().HasMaxLength(20);
            e.Property(p => p.RecipientName).IsRequired().HasMaxLength(200);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}