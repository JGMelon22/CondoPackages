using System.Security.Claims;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Deliveries;
using CondoPackages.Web.Services.KeyLoans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ReportsController(IDeliveryService deliveryService, IKeyLoanService keyLoanService) : Controller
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

    [HttpGet]
    public IActionResult KeyLoans()
    {
        var today = DateOnly.FromDateTime(CondominiumTime.ToLocal(DateTime.UtcNow));
        var firstOfPreviousMonth = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);

        return View(new KeyLoanReportViewModel
        {
            From = firstOfPreviousMonth,
            To = firstOfPreviousMonth.AddMonths(1).AddDays(-1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> KeyLoans(KeyLoanReportViewModel model)
    {
        if (model.Area is { } area && !Enum.IsDefined(area))
            ModelState.AddModelError(nameof(model.Area), "Escolha uma chave válida.");

        if (model.Status is { } status && !Enum.IsDefined(status))
            ModelState.AddModelError(nameof(model.Status), "Escolha um status válido.");

        if (ModelState.IsValid && !KeyLoanReportPeriod.IsValid(model.From!.Value, model.To!.Value))
            ModelState.AddModelError(string.Empty,
                                     $"A data final não pode ser anterior à inicial, e o período pode ter no máximo {KeyLoanReportPeriod.MaxDays} dias.");

        if (!ModelState.IsValid)
            return View(model);

        var file = await keyLoanService.ExportReportAsync(
            ActorUserId, model.Area, model.Status, model.From!.Value, model.To!.Value);

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(file.Content, KeyLoanReportFile.ContentType, file.FileName);
    }
}
