using System.Security.Claims;
using CondoPackages.Web.Controllers;
using CondoPackages.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Filters;

public sealed class RequirePasswordChangeFilter(AppDbContext dbContext) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null || IsExit(context) || !await MustChangePasswordAsync(userId, context))
        {
            await next();
            return;
        }

        context.Result = new RedirectToActionResult(nameof(AccountController.ChangePassword), "Account", null);
    }

    private async Task<bool> MustChangePasswordAsync(string userId, ActionExecutingContext context)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.MustChangePassword)
            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);
    }

    private static bool IsExit(ActionExecutingContext context)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor action)
            return false;

        return (action.ControllerName, action.ActionName) is
            ("Account", nameof(AccountController.ChangePassword) or nameof(AccountController.Logout))
            or ("Home", nameof(HomeController.Error));
    }
}