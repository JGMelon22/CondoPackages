using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Audit;
using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Services.Deliveries;

public class DeliveryService(AppDbContext dbContext) : IDeliveryService
{
    public async Task CreateAsync(
        string actorUserId, CreateDeliveryViewModel model, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentNullException.ThrowIfNull(model);

        var nowUtc = DateTime.UtcNow;

        var delivery = new Delivery
        {
            Apartment = model.Apartment.Trim(),
            RecipientName = model.RecipientName.Trim(),
            Carrier = NullIfBlank(model.Carrier),
            TrackingCode = NullIfBlank(model.TrackingCode),
            Description = NullIfBlank(model.Description),
            ReceivedAtUtc = nowUtc,
            ReceivedByUserId = actorUserId,
            Status = DeliveryStatus.Pending
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Deliveries.Add(delivery);
        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryCreated(delivery, actorUserId, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
