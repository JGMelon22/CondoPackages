using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Users;
using CondoPackages.Web.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController(AppDbContext dbContext, UserAdministrationService userAdministration) : Controller
{
    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var nowUtc = DateTimeOffset.UtcNow;

        var rows = await dbContext.Users
            .AsNoTracking()
            .OrderBy(u => u.UserName)
            .ThenBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.LockoutEnd,
                u.MustChangePassword,
                Role = (from ur in dbContext.UserRoles
                    join r in dbContext.Roles on ur.RoleId equals r.Id
                    where ur.UserId == u.Id
                    orderby r.Name
                    select r.Name).FirstOrDefault()
            }).ToListAsync();

        var items = rows
            .Select(r => new UserListItem
            {
                Id = r.Id,
                UserName = r.UserName ?? string.Empty,
                Role = r.Role,
                Status = r.LockoutEnd.ToUserStatus(nowUtc),
                MustChangePassword = r.MustChangePassword
            }).ToList();

        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var outcome = await userAdministration.CreateAsync(ActorUserId, model.UserName, model.Role);

        return outcome switch
        {
            UserCreated created => View("Created",
                new UserCreatedViewModel(model.UserName.Trim(), model.Role, created.TemporaryPassword)),
            InvalidRole => FormError(model, nameof(model.Role),
                "Escolha um dos papéis da lista."),
            InvalidUserName => FormError(model, nameof(model.UserName),
                "O nome de usuário só pode ter letras sem acento, números e os símbolos - . _ @ +"),
            DuplicateUserName => FormError(model, nameof(model.UserName),
                "Já existe um usuário com esse nome."),
            UnexpectedFailure => FormError(model, string.Empty,
                "Não foi possível criar o usuário. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException("Resultado de CreateUserOutcome sem tratamento no UsersController.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> Deactivate(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new { u.Id, u.UserName })
            .FirstOrDefaultAsync();

        if (user is null)
            return NotFound();

        return View(new DeactivateUserConfirmationViewModel(user.Id, user.UserName ?? string.Empty));
    }

    // Tem que usar assim por causa da mesma assinatura de método
    [HttpPost]
    [ActionName("Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateConfirmed(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var outcome = await userAdministration.DeactivateAsync(ActorUserId, id);

        return outcome switch
        {
            UserDeactivated => RedirectWithSuccess(
                "Usuário desativado. A sessão aberta dele será encerrada em instantes."),
            UserNotFound => RedirectWithError("Usuário não encontrado."),
            CannotActOnOwnAccount => RedirectWithError("Você não pode desativar a sua própria conta."),
            LastFunctionalAdmin => RedirectWithError("Não é possível desativar o último administrador ativo."),
            AlreadyDeactivated => RedirectWithError("Este usuário já está desativado."),
            UnexpectedFailure => RedirectWithError(
                "Não foi possível desativar o usuário. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException(
                "Resultado de DeactivateUserOutcome sem tratamento no UsersController.")
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var outcome = await userAdministration.ReactivateAsync(ActorUserId, id);

        return outcome switch
        {
            UserReactivated => RedirectWithSuccess("Usuário reativado."),
            UserNotFound => RedirectWithError("Usuário não encontrado."),
            CannotActOnOwnAccount => RedirectWithError("Você não pode reativar a sua própria conta."),
            NotDeactivated => RedirectWithError("Este usuário não está desativado."),
            UnexpectedFailure => RedirectWithError(
                "Não foi possível reativar o usuário. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException(
                "Resultado de ReactivateUserOutcome sem tratamento no UsersController.")
        };
    }

    private ViewResult FormError(CreateUserViewModel model, string key, string message)
    {
        ModelState.AddModelError(key, message);
        return View(model);
    }

    private RedirectToActionResult RedirectWithSuccess(string message)
    {
        TempData["Success"] = message;
        return RedirectToAction(nameof(Index));
    }

    private RedirectToActionResult RedirectWithError(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}