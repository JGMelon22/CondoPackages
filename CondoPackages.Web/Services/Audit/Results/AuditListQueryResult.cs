using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.ViewModels.Audit;

namespace CondoPackages.Web.Services.Audit.Results;

public sealed record AuditListQueryResult(
    bool HasInvalidPeriod,
    PagedResponseOffSet<AuditListItem> Page);
