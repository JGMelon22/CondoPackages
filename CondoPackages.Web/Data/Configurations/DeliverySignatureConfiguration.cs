using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondoPackages.Web.Data.Configurations;

public class DeliverySignatureConfiguration : IEntityTypeConfiguration<DeliverySignature>
{
    public void Configure(EntityTypeBuilder<DeliverySignature> builder)
    {
        builder.ToTable("delivery_signatures");

        builder.HasKey(s => s.DeliveryId);
        builder.Property(s => s.DeliveryId).ValueGeneratedNever();

        builder.Property(s => s.Content).IsRequired();
        builder.Property(s => s.ContentType).IsRequired().HasMaxLength(20);

        builder.HasOne<Delivery>()
            .WithOne()
            .HasForeignKey<DeliverySignature>(s => s.DeliveryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
