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

        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                          throw new InvalidOperationException("Usuário autenticado sem identificador.");

        var outcome = await userAdministration.CreateAsync(actorUserId, model.UserName, model.Role);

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

    private ViewResult FormError(CreateUserViewModel model, string key, string message)
    {
        ModelState.AddModelError(key, message);
        return View(model);
    }
}