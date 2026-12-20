using System.Globalization;
using System.Linq.Expressions;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Services.KeyLoans.Results;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CondoPackages.Web.Services.KeyLoans;

public class KeyLoanService(AppDbContext dbContext, IKeyLoanReportWorkbook keyLoanReportWorkbook) : IKeyLoanService
{
    private const int PageSize = 20;

    private static readonly Expression<Func<KeyLoan, KeyLoanListItem>> ToListItem = k => new KeyLoanListItem(
        k.Id, k.Area, k.Apartment, k.ResidentName, k.Status,
        k.PickedUpAtUtc, k.ReturnedAtUtc, k.CancelledAtUtc, k.CancellationReason);

    public async Task<KeyLoanSummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.KeyLoans
            .AsNoTracking()
            .Where(k => k.Id == id)
            .Select(k => new KeyLoanSummary(k.Id, k.Area, k.Apartment, k.ResidentName, k.Status, k.PickedUpAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<KeyLoanListItem>> ListActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.KeyLoans
            .AsNoTracking()
            .Where(k => k.Status == KeyLoanStatus.PickedUp)
            .OrderBy(k => k.PickedUpAtUtc)
            .Select(ToListItem)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResponseOffSet<KeyLoanListItem>> ListHistoryAsync(
        int page, CancellationToken cancellationToken = default)
    {
        var query = dbContext.KeyLoans.AsNoTracking();

        var totalRecords = await query.CountAsync(cancellationToken);

        var totalPages = (totalRecords + PageSize - 1) / PageSize;
        var currentPage = Math.Clamp(page, 1, Math.Max(1, totalPages));

        var items = await query
            .OrderByDescending(k => k.PickedUpAtUtc)
            .ThenByDescending(k => k.Id)
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .Select(ToListItem)
            .ToListAsync(cancellationToken);

        return new PagedResponseOffSet<KeyLoanListItem>(items, currentPage, PageSize, totalRecords);
    }

    public async Task<PickUpKeyOutcome> PickUpAsync(
        string actorUserId, KeyArea area, string apartment, string residentName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(apartment);
        ArgumentException.ThrowIfNullOrWhiteSpace(residentName);

        if (!Enum.IsDefined(area))
            throw new ArgumentOutOfRangeException(nameof(area), "Área de chave inexistente.");

        var trimmedApartment = apartment.Trim();
        if (!ApartmentCatalog.Contains(trimmedApartment))
            throw new ArgumentException("Apartamento fora do catálogo.", nameof(apartment));

        var nowUtc = DateTime.UtcNow;
        var loan = KeyLoan.PickUp(area, trimmedApartment, residentName.Trim(), actorUserId, nowUtc);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.KeyLoans.Add(loan);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsActiveAreaViolation(exception))
        {
            // Outra retirada da mesma chave chegou primeiro (ou a tela estava desatualizada).
            return new KeyAlreadyInUse();
        }

        dbContext.AuditEvents.Add(AuditEvent.ForKeyLoanPickedUp(loan, actorUserId, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new KeyLoanPickedUp();
    }

    public async Task<ReturnKeyOutcome> ReturnAsync(
        string actorUserId, int id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

        var loan = await dbContext.KeyLoans
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);

        if (loan is null)
            return new KeyLoanNotFound();

        var nowUtc = DateTime.UtcNow;

        if (!loan.TryReturn(actorUserId, nowUtc))
            return new KeyLoanConflict();

        dbContext.AuditEvents.Add(AuditEvent.ForKeyLoanReturned(loan, actorUserId, nowUtc));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new KeyLoanConflict();
        }

        return new KeyLoanReturned();
    }

    public async Task<CancelKeyOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        var loan = await dbContext.KeyLoans
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);

        if (loan is null)
            return new KeyLoanNotFound();

        var nowUtc = DateTime.UtcNow;
        var trimmedReason = reason.Trim();

        if (!loan.TryCancel(trimmedReason, actorUserId, nowUtc))
            return new KeyLoanConflict();

        dbContext.AuditEvents.Add(AuditEvent.ForKeyLoanCancelled(loan, actorUserId, nowUtc, trimmedReason));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new KeyLoanConflict();
        }

        return new KeyLoanCancelled();
    }

    public async Task<KeyLoanReportFile> ExportReportAsync(
        string actorUserId, KeyArea? area, KeyLoanStatus? status, DateOnly periodFrom, DateOnly periodTo,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

        var rows = await ListForReportAsync(area, status, periodFrom, periodTo, cancellationToken);
        var content = keyLoanReportWorkbook.Build(rows);

        dbContext.AuditEvents.Add(AuditEvent.ForKeyLoanReportExported(
            actorUserId, DateTime.UtcNow, area, status, periodFrom, periodTo, rows.Count));

        await dbContext.SaveChangesAsync(cancellationToken);

        return new KeyLoanReportFile(content, ReportFileName(periodFrom, periodTo));
    }

    private async Task<List<KeyLoanReportRow>> ListForReportAsync(
        KeyArea? area, KeyLoanStatus? status, DateOnly periodFrom, DateOnly periodTo,
        CancellationToken cancellationToken)
    {
        if (!KeyLoanReportPeriod.IsValid(periodFrom, periodTo))
            throw new ArgumentException(
            $"Período inválido para o relatório (máximo de {KeyLoanReportPeriod.MaxDays} dias).",
            nameof(periodTo));

        if (area is { } definedArea && !Enum.IsDefined(definedArea))
            throw new ArgumentOutOfRangeException(nameof(area), "Área de chave inexistente.");

        if (status is { } definedStatus && !Enum.IsDefined(definedStatus))
            throw new ArgumentOutOfRangeException(nameof(status), "Status de chave inexistente.");

        var startUtc = CondominiumTime.StartOfDayUtc(periodFrom);
        var query = dbContext.KeyLoans
            .AsNoTracking()
            .Where(k => k.PickedUpAtUtc >= startUtc);

        if (periodTo < DateOnly.MaxValue)
        {
            var endUtc = CondominiumTime.StartOfDayUtc(periodTo.AddDays(1));
            query = query.Where(k => k.PickedUpAtUtc < endUtc);
        }

        if (area is { } selectedArea)
            query = query.Where(k => k.Area == selectedArea);

        if (status is { } selectedStatus)
            query = query.Where(k => k.Status == selectedStatus);

        return await query
            .OrderBy(k => k.PickedUpAtUtc)
            .ThenBy(k => k.Id)
            .Select(k => new KeyLoanReportRow(
                k.Area, k.Apartment, k.Status, k.PickedUpAtUtc, k.ReturnedAtUtc, k.CancelledAtUtc))
            .ToListAsync(cancellationToken);
    }

    private static string ReportFileName(DateOnly periodFrom, DateOnly periodTo)
    {
        return $"chaves_{periodFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $"_a_{periodTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.xlsx";
    }

    private static bool IsActiveAreaViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
    }
}
