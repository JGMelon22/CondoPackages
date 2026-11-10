using System.Security.Claims;
using CondoPackages.Web.Data;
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

    [HttpGet]
    public async Task<IActionResult> Index(DeliveryListFilter filter)
    {
        var query = dbContext.Deliveries.AsNoTracking();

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
        => View(new CreatePackageViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePackageViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? throw new InvalidOperationException("Usuário autenticado sem identificador.");

        var delivery = new Delivery
        {
            Apartment = model.Apartment.Trim(),
            RecipientName = model.RecipientName.Trim(),
            Carrier = NullIfBlank(model.Carrier),
            TrackingCode = NullIfBlank(model.TrackingCode),
            Description = NullIfBlank(model.Description),
            ReceivedAtUtc = DateTime.UtcNow,
            ReceivedByUserId = userId,
            Status = DeliveryStatus.Pending
        };

        dbContext.Deliveries.AddRange(delivery);
        await dbContext.SaveChangesAsync();

        TempData["Success"] = "Encomenda registrada com sucesso.";
        return RedirectToAction(nameof(Create));
    }

    private static string? NullIfBlank(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }
}