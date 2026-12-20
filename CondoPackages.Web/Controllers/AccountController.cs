using System.Diagnostics;
using System.Security.Claims;
using CondoPackages.Web.Models.ViewModels.Account;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Users;
using CondoPackages.Web.Services.Users.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

public class AccountController(
    SignInManager<ApplicationUser> signInManager,
    IUserAdministrationService userAdministration) : Controller
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        throw new InvalidOperationException("Usuário autenticado sem identificador.");

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var result = await signInManager.PasswordSignInAsync(
            model.UserName,
            model.Password,
            false,
            true
        );

        if (result.Succeeded)
            return RedirectToLocal(returnUrl);

        // Mesma mensagem para credenciais inválidas, bloqueio temporário e conta desativada
        ModelState.AddModelError(
            string.Empty,
            "Usuário ou senha inválidos, ou acesso indisponível. Se precisar, fale com o administrador.");

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var outcome = await userAdministration.ChangeOwnPasswordAsync(
            CurrentUserId, model.CurrentPassword, model.NewPassword);

        return outcome switch
        {
            PasswordChanged => await RefreshSessionAndRedirectAsync(),
            WrongCurrentPassword => FormError(model, nameof(model.CurrentPassword),
                "A senha atual está incorreta."),
            WeakPassword => FormError(model, nameof(model.NewPassword),
                "A nova senha precisa ter pelo menos 10 caracteres, com letra maiúscula, minúscula, número e símbolo."),
            NewPasswordSameAsCurrent => FormError(model, nameof(model.NewPassword),
                "A nova senha precisa ser diferente da atual."),
            UserNotFound or UnexpectedFailure => FormError(model, string.Empty,
                "Não foi possível alterar a senha. Tente de novo; se continuar, avise o responsável pelo sistema."),
            _ => throw new UnreachableException(
                "Resultado de ChangeOwnPasswordOutcome sem tratamento no AccountController.")
        };
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private ViewResult FormError(ChangePasswordViewModel model, string key, string message)
    {
        ModelState.AddModelError(key, message);
        return View(model);
    }

    private async Task<IActionResult> RefreshSessionAndRedirectAsync()
    {
        var user = await signInManager.UserManager.GetUserAsync(User);
        if (user is not null)
            await signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Senha alterada com sucesso.";
        return RedirectToAction(nameof(ChangePassword));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }
}
