using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AuditController(IAuditQueryService auditQueryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(AuditListFilter filter)
    {
        var result = await auditQueryService.ListAsync(filter);

        if (result.HasInvalidPeriod)
            ModelState.AddModelError(string.Empty, "A data final não pode ser anterior à data inicial.");

        AuditListViewModel model = new()
        {
            Filter = filter,
            Result = result.Page
        };

        return View(model);
    }
}
