using System.Diagnostics;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models.ViewModels;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.ViewModels.Home;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Deliveries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class HomeController(IDeliveryService deliveryService) : Controller
{
    private const int RecentPendingSize = 10;

    public async Task<IActionResult> Index()
    {
        var pendingCount = await deliveryService.CountPendingAsync();
        var recentPending = await deliveryService.ListRecentPendingAsync(RecentPendingSize);
        return View(new HomeIndexViewModel(pendingCount, recentPending));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
