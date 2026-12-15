using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Paging;
using CondoPackages.Web.Models.Users;
using CondoPackages.Web.Services.Deliveries;
using CondoPackages.Web.Services.Deliveries.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class DeliveriesController(AppDbContext dbContext,
                                  IDeliveryService deliveryService) : Controller
{
    private const int PageSize = 20;
    private const string LikeEscape = "\\";

    private const string ConflictMessage =
        "Esta encomenda já foi alterada (por outro envio, outra aba ou outro usuário). " +
        "A lista foi atualizada; confira o status atual antes de tentar novamente.";

    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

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

        await deliveryService.CreateAsync(ActorUserId, model);

        TempData["Success"] = "Encomenda registrada com sucesso.";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public async Task<IActionResult> Deliver(int id)
    {
        var summary = await deliveryService.GetSummaryAsync(id);

        if (summary is null)
            return NotFound();

        if (summary.Status != DeliveryStatus.Pending)
            return RedirectToIndexWithError(ConflictMessage);

        SetDeliverySummary(summary);

        return View(new DeliveryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deliver(int id, DeliveryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var summary = await deliveryService.GetSummaryAsync(id);

            if (summary is null)
                return NotFound();

            SetDeliverySummary(summary);
            return View(model);
        }

        var outcome = await deliveryService.DeliverAsync(ActorUserId, id, model.CollectedByName);

        return outcome switch
        {
            DeliveryDelivered => RedirectToHomeWithSuccess("Entrega registrada com sucesso."),
            DeliveryNotFound => NotFound(),
            DeliveryConflict => RedirectToIndexWithError(ConflictMessage),
            _ => throw new UnreachableException(
                "Resultado de DeliverOutcome sem tratamento no DeliveriesController.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> Cancel(int id)
    {
        var summary = await deliveryService.GetSummaryAsync(id);

        if (summary is null)
            return NotFound();

        if (summary.Status != DeliveryStatus.Pending)
            return RedirectToIndexWithError(ConflictMessage);

        SetDeliverySummary(summary);

        return View(new CancelViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancelViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var summary = await deliveryService.GetSummaryAsync(id);

            if (summary is null)
                return NotFound();

            SetDeliverySummary(summary);
            return View(model);
        }

        var outcome = await deliveryService.CancelAsync(ActorUserId, id, model.CancellationReason);

        return outcome switch
        {
            DeliveryCancelled => RedirectToIndexWithSuccess("Encomenda cancelada com sucesso."),
            DeliveryNotFound => NotFound(),
            DeliveryConflict => RedirectToIndexWithError(ConflictMessage),
            _ => throw new UnreachableException(
                "Resultado de CancelOutcome sem tratamento no DeliveriesController.")
        };
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private void SetDeliverySummary(DeliverySummary summary)
    {
        ViewData["DeliveryId"] = summary.Id;
        ViewData["Apartment"] = summary.Apartment;
        ViewData["RecipientName"] = summary.RecipientName;
    }

    private RedirectToActionResult RedirectToIndexWithSuccess(string message)
    {
        TempData["Success"] = message;
        return RedirectToAction(nameof(Index));
    }

    private RedirectToActionResult RedirectToIndexWithError(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    private RedirectToActionResult RedirectToHomeWithSuccess(string message)
    {
        TempData["Success"] = message;
        return RedirectToAction(nameof(HomeController.Index), "Home");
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
