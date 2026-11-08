using System.Security.Claims;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class DeliveriesController(AppDbContext dbContext) : Controller
{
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

        dbContext.Packages.AddRange(delivery);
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