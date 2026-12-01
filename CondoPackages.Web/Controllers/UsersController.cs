using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController(AppDbContext dbContext) : Controller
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
}