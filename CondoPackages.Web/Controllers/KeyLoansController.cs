using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.KeyLoans;
using CondoPackages.Web.Services.KeyLoans.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class KeyLoansController(IKeyLoanService keyLoanService) : Controller
{
    private const string ConflictMessage =
        "Este empréstimo já foi alterado (por outro envio, outra aba ou outro usuário). " +
        "A tela foi atualizada; confira o estado atual antes de tentar novamente.";

    private const string InUseMessage =
        "Esta chave já está em uso (outra retirada foi registrada antes). " +
        "A tela foi atualizada; confira com quem ela está.";

    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1)
    {
        var active = await keyLoanService.ListActiveAsync();
        var history = await keyLoanService.ListHistoryAsync(page);

        return View(new KeyLoansIndexViewModel(active, history));
    }

    [HttpGet]
    public IActionResult PickUp(KeyArea? area)
    {
        if (area is not { } value || !Enum.IsDefined(value))
            return NotFound();

        ViewData["Area"] = value;

        return View(new PickUpKeyViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PickUp(KeyArea? area, PickUpKeyViewModel model)
    {
        if (area is not { } value || !Enum.IsDefined(value))
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["Area"] = value;
            return View(model);
        }

        var outcome = await keyLoanService.PickUpAsync(ActorUserId, value, model.Apartment, model.ResidentName);

        return outcome switch
        {
            KeyLoanPickedUp => RedirectToIndexWithSuccess("Chave retirada com sucesso."),
            KeyAlreadyInUse => RedirectToIndexWithError(InUseMessage),
            _ => throw new UnreachableException(
                "Resultado de PickUpKeyOutcome sem tratamento no KeyLoansController.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        var summary = await keyLoanService.GetSummaryAsync(id);

        if (summary is null)
            return NotFound();

        if (summary.Status != KeyLoanStatus.PickedUp)
            return RedirectToIndexWithError(ConflictMessage);

        return View(summary);
    }

    [HttpPost]
    [ActionName(nameof(Return))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnConfirmed(int id)
    {
        var outcome = await keyLoanService.ReturnAsync(ActorUserId, id);

        return outcome switch
        {
            KeyLoanReturned => RedirectToIndexWithSuccess("Devolução registrada com sucesso."),
            KeyLoanNotFound => NotFound(),
            KeyLoanConflict => RedirectToIndexWithError(ConflictMessage),
            _ => throw new UnreachableException(
                "Resultado de ReturnKeyOutcome sem tratamento no KeyLoansController.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> Cancel(int id)
    {
        var summary = await keyLoanService.GetSummaryAsync(id);

        if (summary is null)
            return NotFound();

        if (summary.Status != KeyLoanStatus.PickedUp)
            return RedirectToIndexWithError(ConflictMessage);

        ViewData["Loan"] = summary;

        return View(new CancelViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancelViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var summary = await keyLoanService.GetSummaryAsync(id);

            if (summary is null)
                return NotFound();

            ViewData["Loan"] = summary;
            return View(model);
        }

        var outcome = await keyLoanService.CancelAsync(ActorUserId, id, model.CancellationReason);

        return outcome switch
        {
            KeyLoanCancelled => RedirectToIndexWithSuccess("Registro de empréstimo cancelado com sucesso."),
            KeyLoanNotFound => NotFound(),
            KeyLoanConflict => RedirectToIndexWithError(ConflictMessage),
            _ => throw new UnreachableException(
                "Resultado de CancelKeyOutcome sem tratamento no KeyLoansController.")
        };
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
}
