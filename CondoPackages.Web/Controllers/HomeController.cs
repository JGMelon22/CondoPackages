using System.Diagnostics;
using CondoPackages.Web.Data;
using CondoPackages.Web.Models;
using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Home;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.OperatorOrAdmin)]
public class HomeController(AppDbContext dbContext) : Controller
{
    private const int RecentPendingSize = 10;

    public async Task<IActionResult> Index()
    {
        var pending = dbContext.Deliveries
            .AsNoTracking()
            .Where(d => d.Status == DeliveryStatus.Pending);

        var pendingCount = await pending.CountAsync();

        var recentPending = await pending
            .OrderByDescending(d => d.ReceivedAtUtc)
            .ThenByDescending(d => d.Id)
            .Take(RecentPendingSize)
            .Select(d => new DeliveryListItem
            {
                Id = d.Id,
                Apartment = d.Apartment,
                RecipientName = d.RecipientName,
                Carrier = d.Carrier,
                TrackingCode = d.TrackingCode,
                Status = d.Status,
                ReceivedAtUtc = d.ReceivedAtUtc
            })
            .ToListAsync();

        return View(new HomeIndexViewModel(pendingCount, recentPending));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
