using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Users;
using CondoPackages.Web.Services.Users.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController(AppDbContext dbContext, IUserAdministrationService userAdministration) : Controller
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

        if (id == ActorUserId)
            return RedirectWithError("Você não pode desativar a sua própria conta.");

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

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        if (id == ActorUserId)
            return RedirectWithError(
                "Você não pode redefinir a sua própria senha por aqui. Use \"Alterar senha\" no menu.");

        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new { u.Id, u.UserName })
            .FirstOrDefaultAsync();

        if (user is null)
            return NotFound();

        return View(new ResetPasswordConfirmationViewModel(user.Id, user.UserName ?? string.Empty));
    }

    [HttpPost]
    [ActionName("ResetPassword")]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ResetPasswordConfirmed(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var outcome = await userAdministration.ResetPasswordAsync(ActorUserId, id);

        return outcome switch
        {
            PasswordReset reset => View("PasswordReset",
                new PasswordResetViewModel(reset.UserName, reset.TemporaryPassword)),
            UserNotFound => RedirectWithError("Usuário não encontrado."),
            CannotActOnOwnAccount => RedirectWithError(
                "Você não pode redefinir a sua própria senha por aqui. Use \"Alterar senha\" no menu."),
            UnexpectedFailure => RedirectWithError(
                "Não foi possível redefinir a senha. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException(
                "Resultado de ResetPasswordOutcome sem tratamento no UsersController.")
        };
    }

    [HttpGet]
    public async Task<IActionResult> ChangeRole(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        if (id == ActorUserId)
            return RedirectWithError("Você não pode trocar o seu próprio papel.");

        if (!await SetRoleSummaryAsync(id))
            return NotFound();

        var currentRole = ViewData["CurrentRole"] as string;
        return View(new ChangeRoleViewModel { Role = currentRole ?? string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string? id, ChangeRoleViewModel model)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        if (!ModelState.IsValid)
            return await RoleFormErrorAsync(id, model, null, null);

        var outcome = await userAdministration.ChangeRoleAsync(ActorUserId, id, model.Role);

        return outcome switch
        {
            UserRoleChanged => RedirectWithSuccess(
                "Papel alterado. A sessão aberta dessa pessoa será encerrada em instantes e ela entra de novo com o papel novo."),
            UserNotFound => RedirectWithError("Usuário não encontrado."),
            CannotActOnOwnAccount => RedirectWithError("Você não pode trocar o seu próprio papel."),
            LastFunctionalAdmin => RedirectWithError("Não é possível rebaixar o último administrador ativo."),
            RoleUnchanged => await RoleFormErrorAsync(id, model, nameof(model.Role),
                "Este usuário já tem esse papel. Escolha outro."),
            InvalidRole => await RoleFormErrorAsync(id, model, nameof(model.Role),
                "Escolha um dos papéis da lista."),
            UnexpectedFailure => await RoleFormErrorAsync(id, model, string.Empty,
                "Não foi possível trocar o papel. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException(
                "Resultado de ChangeRoleOutcome sem tratamento no UsersController.")
        };
    }

    private ViewResult FormError(CreateUserViewModel model, string key, string message)
    {
        ModelState.AddModelError(key, message);
        return View(model);
    }

    private async Task<bool> SetRoleSummaryAsync(string id)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new
            {
                u.UserName,
                Role = (from ur in dbContext.UserRoles
                        join r in dbContext.Roles on ur.RoleId equals r.Id
                        where ur.UserId == u.Id
                        orderby r.Name
                        select r.Name).FirstOrDefault()
            })
            .FirstOrDefaultAsync();

        if (user is null)
            return false;

        ViewData["UserId"] = id;
        ViewData["UserName"] = user.UserName ?? string.Empty;
        ViewData["CurrentRole"] = user.Role;
        return true;
    }

    private async Task<IActionResult> RoleFormErrorAsync(
        string id, ChangeRoleViewModel model, string? key, string? message)
    {
        if (!await SetRoleSummaryAsync(id))
            return NotFound();

        if (key is not null && message is not null)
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
