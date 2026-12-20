using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Services.Audit.Results;

namespace CondoPackages.Web.Services.Audit;

public interface IAuditQueryService
{
    Task<AuditListQueryResult> ListAsync(AuditListFilter filter);
}
