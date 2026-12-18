using CondoPackages.Web.Data.Configurations;
using CondoPackages.Web.Models.Audit;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.KeyLoans;
using CondoPackages.Web.Models.Users;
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
