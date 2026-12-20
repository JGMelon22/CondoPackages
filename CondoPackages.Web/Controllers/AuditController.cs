using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AuditController(AppDbContext dbContext) : Controller
{
    private const int PageSize = 20;

    [HttpGet]
    public async Task<IActionResult> Index(AuditListFilter filter)
    {
        var invalidPeriod = filter.From > filter.To;

        if (invalidPeriod)
            ModelState.AddModelError(string.Empty, "A data final não pode ser anterior à data inicial.");

        var query = ApplyFilter(dbContext.AuditEvents.AsNoTracking(), filter, !invalidPeriod);

        var totalRecords = await query.CountAsync();

        var totalPages = (totalRecords + PageSize - 1) / PageSize;
        var page = Math.Clamp(filter.Page, 1, Math.Max(1, totalPages));
        filter.Page = page;

        var items = await (
                from a in query
                    .OrderByDescending(e => e.OccurredAtUtc)
                    .ThenByDescending(e => e.Id)
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize)
                join u in dbContext.Users.AsNoTracking() on a.UserId equals u.Id into users
                from u in users.DefaultIfEmpty()
                orderby a.OccurredAtUtc descending, a.Id descending
                select new AuditListItem
                {
                    Id = a.Id,
                    OccurredAtUtc = a.OccurredAtUtc,
                    UserName = u.UserName,
                    Action = a.Action,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    OldValues = a.OldValues,
                    NewValues = a.NewValues,
                    Reason = a.Reason
                })
            .ToListAsync();

        AuditListViewModel model = new()
        {
            Filter = filter,
            Result = new PagedResponseOffSet<AuditListItem>(items, page, PageSize, totalRecords)
        };

        return View(model);
    }

    private static IQueryable<AuditEvent> ApplyFilter(IQueryable<AuditEvent> query, AuditListFilter filter,
        bool applyPeriod)
    {
        if (filter.ActionType is { } action)
            query = query.Where(a => a.Action == action);

        if (applyPeriod)
        {
            if (filter.From is { } fromDate)
            {
                var startUtc = CondominiumTime.StartOfDayUtc(fromDate);
                query = query.Where(a => a.OccurredAtUtc >= startUtc);
            }

            if (filter.To is { } toDate && toDate < DateOnly.MaxValue)
            {
                var endUtc = CondominiumTime.StartOfDayUtc(toDate.AddDays(1));
                query = query.Where(a => a.OccurredAtUtc < endUtc);
            }
        }

        return query;
    }
}
