using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondoPackages.Web.Data.Configurations;

public class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("audit_events");
        builder.Property(p => p.Action).HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.EntityType).IsRequired().HasMaxLength(50);
        builder.Property(p => p.EntityId).IsRequired().HasMaxLength(50);
        builder.Property(p => p.OldValues).HasColumnType("jsonb");
        builder.Property(p => p.NewValues).HasColumnType("jsonb");
        builder.Property(p => p.Reason).HasMaxLength(500);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}