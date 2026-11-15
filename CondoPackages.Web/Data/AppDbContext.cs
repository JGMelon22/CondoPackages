using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) :
    IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Delivery> Deliveries => Set<Delivery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Delivery>(e =>
        {
            e.ToTable("deliveries");
            e.Property(p => p.Apartment).IsRequired().HasMaxLength(20);
            e.Property(p => p.RecipientName).IsRequired().HasMaxLength(200);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Carrier).HasMaxLength(100);
            e.Property(p => p.TrackingCode).HasMaxLength(50);
            e.Property(p => p.Description).HasMaxLength(200);

            e.Property(p => p.CollectedByName).HasMaxLength(200);
            e.Property(p => p.CancellationReason).HasMaxLength(500);

            e.Property(p => p.CollectedByName).HasMaxLength(200);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(p => p.ReceivedByUserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(p => p.DeliveredByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(p => p.CancelledByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}