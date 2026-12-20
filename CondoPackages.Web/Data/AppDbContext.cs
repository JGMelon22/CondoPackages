using CondoPackages.Web.Data.Configurations;
using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) :
    IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<DeliverySignature> DeliverySignatures => Set<DeliverySignature>();
    public DbSet<KeyLoan> KeyLoans => Set<KeyLoan>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new DeliveryConfiguration());
        modelBuilder.ApplyConfiguration(new DeliverySignatureConfiguration());
        modelBuilder.ApplyConfiguration(new KeyLoanConfiguration());
        modelBuilder.ApplyConfiguration(new AuditEventConfiguration());
    }
}
