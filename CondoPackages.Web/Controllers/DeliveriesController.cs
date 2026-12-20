using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Deliveries;
using CondoPackages.Web.Services.Deliveries.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class DeliveriesController(IDeliveryService deliveryService) : Controller
{
    private const string ConflictMessage =
        "Esta encomenda já foi alterada (por outro envio, outra aba ou outro usuário). " +
        "A lista foi atualizada; confira o status atual antes de tentar novamente.";

    private const string InvalidSignatureMessage =
        "Envie uma foto da assinatura em JPEG ou PNG, de até 5 MB.";

    // 5 MiB da foto, mais folga para o nome e para o restante do formulário multipart.
    private const long MaxDeliverRequestBytes = SignatureImageValidator.MaxSizeBytes + 64 * 1024;

    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

    [HttpGet]
    public async Task<IActionResult> Index(DeliveryListFilter filter)
    {
        if (filter.HasInvalidPeriod())
            ModelState.AddModelError(string.Empty, "A data final não pode ser anterior à data inicial.");

        var result = await deliveryService.ListAsync(filter);

        return View(new DeliveryListViewModel { Filter = filter, Result = result });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var details = await deliveryService.GetDetailsAsync(id);

        if (details is null)
            return NotFound();

        return View(details);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Signature(int id)
    {
        var image = await deliveryService.GetSignatureAsync(id);

        if (image is null)
            return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(image.Content, image.ContentType);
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
    [RequestSizeLimit(MaxDeliverRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxDeliverRequestBytes)]
    public async Task<IActionResult> Deliver(int id, DeliveryViewModel model)
    {
        if (!ModelState.IsValid)
            return await DeliverFormWithErrorsAsync(id, model);

        await using var signature = model.Signature!.OpenReadStream();

        var outcome = await deliveryService.DeliverAsync(ActorUserId, id, model.CollectedByName, signature);

        return outcome switch
        {
            DeliveryDelivered => RedirectToHomeWithSuccess("Entrega registrada com sucesso."),
            DeliveryNotFound => NotFound(),
            DeliveryConflict => RedirectToIndexWithError(ConflictMessage),
            DeliveryInvalidSignature => await DeliverFormWithErrorsAsync(id, model, InvalidSignatureMessage),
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

    private async Task<IActionResult> DeliverFormWithErrorsAsync(
        int id, DeliveryViewModel model, string? signatureError = null)
    {
        var summary = await deliveryService.GetSummaryAsync(id);

        if (summary is null)
            return NotFound();

        if (signatureError is not null)
            ModelState.AddModelError(nameof(DeliveryViewModel.Signature), signatureError);

        SetDeliverySummary(summary);
        return View(model);
    }
}
