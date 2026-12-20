using System.Globalization;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Services.Deliveries.Results;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Services.Deliveries;

public class DeliveryService(
    AppDbContext dbContext,
    ISignatureImageValidator signatureImageValidator,
    IDeliveryReportWorkbook deliveryReportWorkbook) : IDeliveryService
{
    private const int PageSize = 20;
    private const string LikeEscape = "\\";

    public async Task<DeliverySummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DeliverySummary(d.Id, d.Apartment, d.RecipientName, d.Status))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<DeliveryDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DeliveryDetails
            {
                Id = d.Id,
                Apartment = d.Apartment,
                RecipientName = d.RecipientName,
                Carrier = d.Carrier,
                TrackingCode = d.TrackingCode,
                Description = d.Description,
                Status = d.Status,
                ReceivedAtUtc = d.ReceivedAtUtc,
                ReceivedByName = dbContext.Users
                            .Where(u => u.Id == d.ReceivedByUserId)
                            .Select(u => u.UserName)
                            .FirstOrDefault(),
                DeliveredAtUtc = d.DeliveredAtUtc,
                DeliveredByName = dbContext.Users
                            .Where(u => u.Id == d.DeliveredByUserId)
                            .Select(u => u.UserName)
                            .FirstOrDefault(),
                CollectedByName = d.CollectedByName,
                HasSignature = dbContext.DeliverySignatures.Any(s => s.DeliveryId == d.Id),
                CancelledAtUtc = d.CancelledAtUtc,
                CancelledByName = dbContext.Users
                            .Where(u => u.Id == d.CancelledByUserId)
                            .Select(u => u.UserName)
                            .FirstOrDefault(),
                CancellationReason = d.CancellationReason
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<SignatureImage?> GetSignatureAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.DeliverySignatures
            .AsNoTracking()
            .Where(s => s.DeliveryId == id)
            .Select(s => new SignatureImage(s.Content, s.ContentType))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResponseOffSet<DeliveryListItem>> ListAsync(
        DeliveryListFilter filter, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        filter.Search = NullIfBlank(filter.Search);

        var query = ApplyFilter(dbContext.Deliveries.AsNoTracking(), filter, !filter.HasInvalidPeriod());

        var totalRecords = await query.CountAsync(cancellationToken);

        var totalPages = (totalRecords + PageSize - 1) / PageSize;
        var page = Math.Clamp(filter.Page, 1, Math.Max(1, totalPages));
        filter.Page = page;

        var items = await query
            .OrderByDescending(d => d.ReceivedAtUtc)
            .ThenByDescending(d => d.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(d => new DeliveryListItem
            {
                Id = d.Id,
                Apartment = d.Apartment,
                RecipientName = d.RecipientName,
                Carrier = d.Carrier,
                TrackingCode = d.TrackingCode,
                Status = d.Status,
                CollectedByName = d.CollectedByName,
                CancellationReason = d.CancellationReason,
                ReceivedAtUtc = d.ReceivedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResponseOffSet<DeliveryListItem>(items, page, PageSize, totalRecords);
    }

    private async Task<List<DeliveryReportRow>> ListForReportAsync(
        DeliveryStatus? status, DateOnly periodFrom, DateOnly periodTo, CancellationToken cancellationToken)
    {
        if (!DeliveryReportPeriod.IsValid(periodFrom, periodTo))
            throw new ArgumentException(
            $"Período inválido para o relatório (máximo de {DeliveryReportPeriod.MaxDays} dias).", nameof(periodTo));

        var filter = new DeliveryListFilter { Status = status, From = periodFrom, To = periodTo };

        return await ApplyFilter(dbContext.Deliveries.AsNoTracking(), filter, applyPeriod: true)
            .OrderBy(d => d.ReceivedAtUtc)
            .ThenBy(d => d.Id)
            .Select(d => new DeliveryReportRow
            {
                Apartment = d.Apartment,
                RecipientName = d.RecipientName,
                Carrier = d.Carrier,
                TrackingCode = d.TrackingCode,
                Status = d.Status,
                ReceivedAtUtc = d.ReceivedAtUtc,
                DeliveredAtUtc = d.DeliveredAtUtc,
                CollectedByName = d.CollectedByName,
                CancelledAtUtc = d.CancelledAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountPendingAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Deliveries
            .AsNoTracking()
            .CountAsync(d => d.Status == DeliveryStatus.Pending, cancellationToken);
    }

    public async Task<List<DeliveryListItem>> ListRecentPendingAsync(
        int take, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(take, 1);

        return await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Status == DeliveryStatus.Pending)
            .OrderByDescending(d => d.ReceivedAtUtc)
            .ThenByDescending(d => d.Id)
            .Take(take)
            .Select(d => new DeliveryListItem
            {
                Id = d.Id,
                Apartment = d.Apartment,
                RecipientName = d.RecipientName,
                Carrier = d.Carrier,
                TrackingCode = d.TrackingCode,
                Status = d.Status,
                CollectedByName = d.CollectedByName,
                CancellationReason = d.CancellationReason,
                ReceivedAtUtc = d.ReceivedAtUtc
            })
            .ToListAsync(cancellationToken);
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

        var delivery = await dbContext.Deliveries
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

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

    public async Task<DeliverOutcome> DeliverAsync(
        string actorUserId, int id, string collectedByName, Stream signature,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(collectedByName);
        ArgumentNullException.ThrowIfNull(signature);

        var content = await signatureImageValidator.ReadWithinLimitAsync(signature, cancellationToken);
        if (content is null || !signatureImageValidator.IsSizeAllowed(content.Length))
            return new DeliveryInvalidSignature();

        var contentType = signatureImageValidator.GetContentType(content);
        if (contentType is null)
            return new DeliveryInvalidSignature();

        var delivery = await dbContext.Deliveries.FindAsync(new object[] { id }, cancellationToken);
        if (delivery is null)
            return new DeliveryNotFound();

        var nowUtc = DateTime.UtcNow;

        if (!delivery.TryMarkAsDelivered(collectedByName.Trim(), actorUserId, nowUtc))
            return new DeliveryConflict();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryDelivered(delivery, actorUserId, nowUtc));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new DeliveryConflict();
        }

        dbContext.DeliverySignatures.Add(new DeliverySignature
        {
            DeliveryId = delivery.Id,
            Content = content,
            ContentType = contentType
        });
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new DeliveryDelivered();
    }

    public async Task<CancelOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        var delivery = await dbContext.Deliveries
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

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

    public async Task<DeliveryReportFile> ExportReportAsync(
        string actorUserId, DeliveryStatus? status, DateOnly periodFrom, DateOnly periodTo,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

        var rows = await ListForReportAsync(status, periodFrom, periodTo, cancellationToken);
        var content = deliveryReportWorkbook.Build(rows);

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryReportExported(
            actorUserId, DateTime.UtcNow, status, periodFrom, periodTo, rows.Count));

        await dbContext.SaveChangesAsync(cancellationToken);

        return new DeliveryReportFile(content, ReportFileName(periodFrom, periodTo));
    }

    private static string ReportFileName(DateOnly periodFrom, DateOnly periodTo)
    {
        return $"encomendas_{periodFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $"_a_{periodTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.xlsx";
    }

    private static IQueryable<Delivery> ApplyFilter(
        IQueryable<Delivery> query, DeliveryListFilter filter, bool applyPeriod)
    {
        if (filter.Search is { } search)
        {
            var pattern = $"%{EscapeLike(search)}%";
            query = query.Where(d =>
                                EF.Functions.ILike(d.Apartment, pattern, LikeEscape) ||
                                EF.Functions.ILike(d.RecipientName, pattern, LikeEscape));
        }

        if (filter.Status is { } status)
            query = query.Where(d => d.Status == status);

        if (applyPeriod)
        {
            if (filter.From is { } fromDate)
            {
                var startUtc = CondominiumTime.StartOfDayUtc(fromDate);
                query = query.Where(d => d.ReceivedAtUtc >= startUtc);
            }

            if (filter.To is { } toDate && toDate < DateOnly.MaxValue)
            {
                var endUtc = CondominiumTime.StartOfDayUtc(toDate.AddDays(1));
                query = query.Where(d => d.ReceivedAtUtc < endUtc);
            }
        }

        return query;
    }

    private static string EscapeLike(string value)
    {
        return value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}
