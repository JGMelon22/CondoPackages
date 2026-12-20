using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondoPackages.Web.Data.Configurations;

public class KeyLoanConfiguration : IEntityTypeConfiguration<KeyLoan>
{
    public void Configure(EntityTypeBuilder<KeyLoan> builder)
    {
        builder.ToTable("key_loans");
        builder.Property(p => p.Area).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.ActiveArea).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Apartment).IsRequired().HasMaxLength(20);
        builder.Property(p => p.ResidentName).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.CancellationReason).HasMaxLength(500);

        builder.HasIndex(p => p.ActiveArea).IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.PickedUpByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.ReturnedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.CancelledByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
