using System.Security.Claims;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Users;
using CondoPackages.Web.Services.Deliveries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ReportsController(IDeliveryService deliveryService) : Controller
{
    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

    [HttpGet]
    public IActionResult Deliveries()
    {
        var today = DateOnly.FromDateTime(CondominiumTime.ToLocal(DateTime.UtcNow));
        var firstOfPreviousMonth = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);

        return View(new DeliveryReportViewModel
        {
            From = firstOfPreviousMonth,
            To = firstOfPreviousMonth.AddMonths(1).AddDays(-1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Deliveries(DeliveryReportViewModel model)
    {
        if (ModelState.IsValid && !DeliveryReportPeriod.IsValid(model.From!.Value, model.To!.Value))
            ModelState.AddModelError(string.Empty,
                                     $"A data final não pode ser anterior à inicial, e o período pode ter no máximo {DeliveryReportPeriod.MaxDays} dias.");

        if (!ModelState.IsValid)
            return View(model);

        var file = await deliveryService.ExportReportAsync(
            ActorUserId, model.Status, model.From!.Value, model.To!.Value);

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(file.Content, DeliveryReportFile.ContentType, file.FileName);
    }
}
