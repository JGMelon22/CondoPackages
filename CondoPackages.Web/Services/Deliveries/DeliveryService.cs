using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Audit;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Services.Deliveries.Results;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Services.Deliveries;

public class DeliveryService(AppDbContext dbContext) : IDeliveryService
{
    public async Task<DeliverySummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DeliverySummary(d.Id, d.Apartment, d.RecipientName, d.Status))
            .FirstOrDefaultAsync(cancellationToken);
    }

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

    public async Task<DeliverOutcome> DeliverAsync(
        string actorUserId, int id, string collectedByName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(collectedByName);

        var delivery = await dbContext.Deliveries.FindAsync(new { id }, cancellationToken);
        if (delivery is null)
            return new DeliveryNotFound();

        var nowUtc = DateTime.UtcNow;

        if (!delivery.TryMarkAsDelivered(collectedByName.Trim(), actorUserId, nowUtc))
            return new DeliveryConflict();

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryDelivered(delivery, actorUserId, nowUtc));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new DeliveryConflict();
        }

        return new DeliveryDelivered();
    }

    public async Task<CancelOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        var delivery = await dbContext.Deliveries.FindAsync(new object[] { id }, cancellationToken);
        if (delivery is null)
            return new DeliveryNotFound();

        var nowUtc = DateTime.UtcNow;
        var trimmedReason = reason.Trim();

        if (!delivery.TryCancel(trimmedReason, actorUserId, nowUtc))
            return new DeliveryConflict();

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryCancelled(delivery, actorUserId, nowUtc, trimmedReason));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new DeliveryConflict();
        }

        return new DeliveryCancelled();
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
