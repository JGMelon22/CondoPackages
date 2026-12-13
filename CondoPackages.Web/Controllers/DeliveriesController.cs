using System.Security.Claims;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Audit;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Paging;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class DeliveriesController(AppDbContext dbContext) : Controller
{
    private const int PageSize = 20;
    private const string LikeEscape = "\\";

    private const string ConflictMessage =
        "Esta encomenda já foi alterada (por outro envio, outra aba ou outro usuário). " +
        "A lista foi atualizada; confira o status atual antes de tentar novamente.";

    [HttpGet]
    public async Task<IActionResult> Index(DeliveryListFilter filter)
    {
        filter.Search = NullIfBlank(filter.Search);

        var invalidPeriod = filter.From > filter.To;

        if (invalidPeriod)
            ModelState.AddModelError(string.Empty, "A data final não pode ser anterior à data inicial.");

        var query = ApplyFilter(dbContext.Deliveries.AsNoTracking(), filter, !invalidPeriod);

        var totalRecords = await query.CountAsync();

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
            .ToListAsync();

        var model = new DeliveryListViewModel
        {
            Filter = filter,
            Result = new PagedResponseOffSet<DeliveryListItem>(items, page, PageSize, totalRecords)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateDeliveryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDeliveryViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? throw new InvalidOperationException("Usuário autenticado sem identificador.");

        var nowUtc = DateTime.UtcNow;

        var delivery = new Delivery
        {
            Apartment = model.Apartment.Trim(),
            RecipientName = model.RecipientName.Trim(),
            Carrier = NullIfBlank(model.Carrier),
            TrackingCode = NullIfBlank(model.TrackingCode),
            Description = NullIfBlank(model.Description),
            ReceivedAtUtc = nowUtc,
            ReceivedByUserId = userId,
            Status = DeliveryStatus.Pending
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        dbContext.Deliveries.Add(delivery);
        await dbContext.SaveChangesAsync();

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryCreated(delivery, userId, nowUtc));
        await dbContext.SaveChangesAsync();

        await transaction.CommitAsync();

        TempData["Success"] = "Encomenda registrada com sucesso.";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public async Task<IActionResult> Deliver(int id)
    {
        var delivery = await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new { d.Apartment, d.RecipientName, d.Status })
            .FirstOrDefaultAsync();

        if (delivery is null)
            return NotFound();

        if (delivery.Status != DeliveryStatus.Pending)
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        SetDeliverySummary(id, delivery.Apartment, delivery.RecipientName);

        return View(new DeliveryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deliver(int id, DeliveryViewModel model)
    {
        var delivery = await dbContext.Deliveries.FindAsync(id);

        if (delivery is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            SetDeliverySummary(id, delivery.Apartment, delivery.RecipientName);
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? throw new InvalidOperationException("Usuário autenticado sem identificador.");

        var nowUtc = DateTime.UtcNow;

        if (!delivery.TryMarkAsDelivered(model.CollectedByName.Trim(), userId, nowUtc))
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryDelivered(delivery, userId, nowUtc));

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Entrega registrada com sucesso.";
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Cancel(int id)
    {
        var delivery = await dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new { d.Apartment, d.RecipientName, d.Status })
            .FirstOrDefaultAsync();

        if (delivery is null)
            return NotFound();

        if (delivery.Status != DeliveryStatus.Pending)
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        SetDeliverySummary(id, delivery.Apartment, delivery.RecipientName);

        return View(new CancelViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancelViewModel model)
    {
        var delivery = await dbContext.Deliveries.FindAsync(id);

        if (delivery is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            SetDeliverySummary(delivery.Id, delivery.Apartment, delivery.RecipientName);
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                     throw new InvalidOperationException("Usuário autenticado sem identificador.");

        var nowUtc = DateTime.UtcNow;
        var reason = model.CancellationReason.Trim();

        if (!delivery.TryCancel(reason, userId, nowUtc))
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        dbContext.AuditEvents.Add(AuditEvent.ForDeliveryCancelled(delivery, userId, nowUtc, reason));

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = ConflictMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Encomenda cancelada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private void SetDeliverySummary(int id, string apartment, string recipientName)
    {
        ViewData["DeliveryId"] = id;
        ViewData["Apartment"] = apartment;
        ViewData["RecipientName"] = recipientName;
    }

    private static IQueryable<Delivery> ApplyFilter(IQueryable<Delivery> query, DeliveryListFilter filter,
        bool applyPeriod)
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
}